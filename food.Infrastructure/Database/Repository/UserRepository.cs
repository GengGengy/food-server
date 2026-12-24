using food.Application.Contracts.Requests.UserAndAuth;
using food.Application.Expand;
using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using food.Domain.Exceptions;
using food.Infrastructure.Database.SQL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;
using System.Net;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace food.Infrastructure.Database.Repository
{
    //TODO 优化代码、sql、日志

    public sealed class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(AppDbContext db, ILogger<UserRepository> logger)
        {
            _logger = logger;
            _db = db;
        }

        public async Task<User> GetUserByEmail(string email, CancellationToken ct = default)
        {
            _logger.LogInformation("GetUserByEmail start: email={Email}", email);
            var emailLower = email.ToLowerInvariant();
            var user = await _db.Users.FirstOrDefaultAsync(f => emailLower.Equals(f.EmailLower), ct);
            _logger.LogInformation("GetUserByEmail result: found={Found}", user is not null);
            return user;
        }

        public async Task<User> GetUserById(Guid id, CancellationToken ct = default)
        {
            _logger.LogInformation("GetUserById start: userId={UserId}", id);
            var user = await _db.Users.FirstOrDefaultAsync(f => id.Equals(f.Id), ct);
            if (user == null)
            {
                _logger.LogWarning("GetUserById not found: userId={UserId}", id);
                throw new KnowException("当前用户不存在");
            }
            return user;
        }

        public async Task<List<User>> GetUserListByLastIdAsync(int pageSize, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isAdmin = null, bool? isDelete = null, string search = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
            {
                _logger.LogWarning("GetUserListByLastId pageSize无效: {PageSize}，使用默认值20", pageSize);
                pageSize = 20;
            }
            if ((lastCreateTime != null && lastId == null) || (lastCreateTime == null && lastId != null) || (lastCreateTime != default && lastId == default) || (lastCreateTime == default && lastId != default))
            {
                _logger.LogWarning("GetUserListByLastId cursor不完整，忽略cursor: time={Time}, id={Id}", lastCreateTime, lastId);
                lastCreateTime = null;
                lastId = null;
            }

            _logger.LogInformation("GetUserListByLastId start: pageSize={PageSize}, search={Search}, isAdmin={IsAdmin}, isDelete={IsDelete}",
                pageSize, search, isAdmin, isDelete);

            var query = _db.Users.AsQueryable();

            if (isAdmin.HasValue)
                query = query.Where(w => w.IsAdmin == isAdmin.Value);

            if (isDelete.HasValue)
                query = isDelete.Value ? query.Where(w => w.DeletedAt != null) : query.Where(w => w.DeletedAt == null);

            if (lastId.HasValue && lastCreateTime.HasValue)
            {
                query = query.Where(w =>
                    w.CreatedAt < lastCreateTime.Value || (w.CreatedAt == lastCreateTime && w.Id < lastId.Value));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var lowSearch = search.ToLowerInvariant();
                query = query.Where(w => w.EmailLower.Contains(lowSearch) || w.DisplayName.Contains(search));
            }

            var userList = await query
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(ct);

            _logger.LogInformation("GetUserListByLastId success: count={Count}", userList.Count);
            return userList;
        }

        public async Task<List<Guid>> GetUserIdsBySearchAsync(string search, CancellationToken ct = default)
        {
            var lowSearch = search.ToLowerInvariant();
            return await _db.Users
                .Where(w => w.DeletedAt == null && (w.EmailLower.Contains(lowSearch) || w.DisplayName.Contains(search)))
                .Select(s => s.Id)
                .ToListAsync(ct);
        }

        public async Task<List<Guid>> GetAllUserIdsAsync(CancellationToken ct = default)
        {
            return await _db.Users
                .Where(w => w.DeletedAt == null)
                .Select(s => s.Id)
                .ToListAsync(ct);
        }

        public async Task<List<Guid>> GetActiveUserIdsAsync(IEnumerable<Guid> userIds, CancellationToken ct = default)
        {
            var ids = userIds?.Where(id => id != Guid.Empty).Distinct().ToList() ?? new List<Guid>();
            if (ids.Count == 0)
                return new List<Guid>();

            return await _db.Users
                .Where(w => w.DeletedAt == null && ids.Contains(w.Id))
                .Select(s => s.Id)
                .ToListAsync(ct);
        }

        public async Task<List<string>> GetAllAllowSendEmailByUserIdsAsync(IEnumerable<Guid> userIds, CancellationToken ct = default)
        {
            return await _db.Users.Where(w => userIds.Contains(w.Id) && w.AllowSendEmail).Select(s => s.EmailLower).ToListAsync(ct);
        }

        public async Task<User> CreateUserAsync(string email, string password, string dispalyName, bool isAdmin = false, CancellationToken ct = default)
        {
            _logger.LogInformation("CreateUserAsync start: email={Email}, isAdmin={IsAdmin}", email, isAdmin);
            var user = new User
            {
                Id = Guid.NewGuid(),
                EmailLower = email.ToLowerInvariant(),
                PasswordHash = password,
                DisplayName = dispalyName,
                IsAdmin = isAdmin
            };

            await _db.Users.AddAsync(user, ct);

            try
            {
                await _db.SaveChangesAsync(ct);
                _logger.LogInformation("CreateUserAsync success: userId={UserId}", user.Id);
                return user;
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException pgEx && pgEx.SqlState == "23505")
            {
                _logger.LogWarning(ex, "CreateUserAsync duplicate email: email={Email}", email);
                throw new KnowException("当前邮箱已经注册");
            }
        }

        public async Task<User> ModifyUserAsync(Guid userId, ModifyUserModel model, CancellationToken ct = default)
        {
            _logger.LogInformation("ModifyUserAsync start: userId={UserId}", userId);
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await _db.Database.BeginTransactionAsync(ct);
                var user = await _db.Users.FromSqlRaw(UserSQL.SELECT_BY_ID_FOR_UPDATE, userId).FirstOrDefaultAsync(ct);
                if (user is null)
                    throw new KnowException(HttpStatusCode.NotFound, "当前用户不存在");

                if (!string.IsNullOrWhiteSpace(model.DisplayName))
                    user.DisplayName = model.DisplayName.Trim();
                if (!string.IsNullOrWhiteSpace(model.Password))
                    user.PasswordHash = model.Password.ToHash_SHA256(user.EmailLower);
                if (model.AllowEmail.HasValue)
                    user.AllowSendEmail = model.AllowEmail.Value;
                
                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            });

            _logger.LogInformation("ModifyUserAsync committed: userId={UserId}", userId);
            return await _db.Users.AsNoTracking().FirstOrDefaultAsync(f => f.Id.Equals(userId), ct)
                ?? throw new KnowException(HttpStatusCode.NotFound, "当前用户不存在");
        }

        public async Task<User> DeleteUserAsync(Guid userId, CancellationToken ct = default)
        {
            if (userId == Guid.Empty)
                throw new KnowException("传入User不能为空。");

            _logger.LogInformation("DeleteUserAsync start: userId={UserId}", userId);
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await _db.Database.BeginTransactionAsync(ct);
                var user = await _db.Users.FromSqlRaw(UserSQL.SELECT_BY_ID_FOR_UPDATE, userId).FirstOrDefaultAsync(ct);
                if (user is null)
                    throw new KnowException(HttpStatusCode.NotFound, "当前用户不存在");

                if (user.DeletedAt is null)
                {
                    user.DeletedAt = DateTimeOffset.UtcNow;
                    await _db.SaveChangesAsync(ct);
                }
                await tx.CommitAsync(ct);
            });

            _logger.LogInformation("DeleteUserAsync committed: userId={UserId}", userId);
            return await _db.Users.AsNoTracking().FirstOrDefaultAsync(f => f.Id.Equals(userId), ct)
                ?? throw new KnowException(HttpStatusCode.NotFound, "当前用户不存在");
        }

        public async Task<User> RestoreUserAsync(Guid userId, CancellationToken ct = default)
        {
            if (userId == Guid.Empty)
                throw new KnowException("传入User不能为空。");

            _logger.LogInformation("RestoreUserAsync start: userId={UserId}", userId);
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await _db.Database.BeginTransactionAsync(ct);
                var user = await _db.Users.FromSqlRaw(UserSQL.SELECT_BY_ID_FOR_UPDATE, userId).FirstOrDefaultAsync(ct);
                if (user is null)
                    throw new KnowException(HttpStatusCode.NotFound, "当前用户不存在");

                if (user.DeletedAt is not null)
                {
                    user.DeletedAt = null;
                    await _db.SaveChangesAsync(ct);
                }
                await tx.CommitAsync(ct);
            });

            _logger.LogInformation("RestoreUserAsync committed: userId={UserId}", userId);
            return await _db.Users.AsNoTracking().FirstOrDefaultAsync(f => f.Id.Equals(userId), ct)
                ?? throw new KnowException(HttpStatusCode.NotFound, "当前用户不存在");
        }
    }
}
