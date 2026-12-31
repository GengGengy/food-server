using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using food.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace food.Infrastructure.Database.Repository
{
    public sealed class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(AppDbContext db, ILogger<UserRepository> logger)
        {
            _logger = logger;
            _db = db;
        }

        public async Task<User?> GetUserByEmailAsync(string email, bool? isDelete = null, CancellationToken ct = default)
        {
            var emailLower = email.ToLowerInvariant();
            var query = _db.Users.AsQueryable();
            if (isDelete.HasValue)
            {
                query = query.Where(w => isDelete.Value ? w.DeletedAt != null : w.DeletedAt == null);
            }
            return await query.FirstOrDefaultAsync(f => emailLower.Equals(f.EmailLower), ct);
        }

        public async Task<User?> GetUserByIdAsync(Guid id, bool? isDelete = null, CancellationToken ct = default)
        {
            var query = _db.Users.AsQueryable();
            if (isDelete.HasValue)
            {
                query = query.Where(w => isDelete.Value ? w.DeletedAt != null : w.DeletedAt == null);
            }
            return await query.FirstOrDefaultAsync(f => id.Equals(f.Id), ct);
        }

        public async Task<List<User>> GetUserListByLastIdAsync(int pageSize, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isAdmin = null, bool? isDelete = null, string search = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
                throw new ArgumentException($"pageSize is null, pageSize：{pageSize}", nameof(pageSize));

            if (lastCreateTime.HasValue != lastId.HasValue)
            {
                lastCreateTime = null;
                lastId = null;
            }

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

            return await query
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<List<Guid>> GetUserIdsBySearchAsync(string search, bool? isDelete = null, CancellationToken ct = default)
        {
            var lowSearch = search.ToLowerInvariant();
            var query = _db.Users.AsQueryable();
            if (isDelete.HasValue)
            {
                query = query.Where(w => isDelete.Value ? w.DeletedAt != null : w.DeletedAt == null);
            }

            return await query
                .Where(w => w.EmailLower.Contains(lowSearch) || w.DisplayName.Contains(search))
                .Select(s => s.Id)
                .ToListAsync(ct);
        }

        public async Task<List<Guid>> GetAllUserIdsAsync(bool? isDelete = null, CancellationToken ct = default)
        {
            var query = _db.Users.AsQueryable();
            if (isDelete.HasValue)
            {
                query = query.Where(w => isDelete.Value ? w.DeletedAt != null : w.DeletedAt == null);
            }

            return await query.Select(s => s.Id).ToListAsync(ct);
        }

        public async Task<List<string>> GetAllAllowSendEmailByUserIdsAsync(IEnumerable<Guid> userIds, CancellationToken ct = default)
        {
            return await _db.Users.Where(w => userIds.Contains(w.Id) && w.AllowSendEmail).Select(s => s.EmailLower).ToListAsync(ct);
        }

        public async Task<User> CreateUserAsync(string email, string passwordHash, string dispalyName, bool isAdmin = false, CancellationToken ct = default)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                EmailLower = email.ToLowerInvariant(),
                PasswordHash = passwordHash,
                DisplayName = dispalyName,
                IsAdmin = isAdmin
            };

            await _db.Users.AddAsync(user, ct);

            try
            {
                await _db.SaveChangesAsync(ct);
                return user;
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException pgEx && pgEx.SqlState == "23505")
            {
                // 并发唯一约束兜底，常规邮箱判重由 Application 层负责
                _logger.LogWarning(ex, "CreateUserAsync duplicate email");
                throw new KnowException("当前邮箱已经注册");
            }
        }

        public async Task<User?> ModifyUserAsync(Guid userId, string displayName, string? passwordHash = null, bool? allowEmail = null, CancellationToken ct = default)
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await _db.Users
                    .Where(w => w.Id.Equals(userId))
                    .ExecuteUpdateAsync(e => e
                        .SetProperty(p => p.DisplayName, p => displayName)
                        .SetProperty(p => p.PasswordHash, p => string.IsNullOrWhiteSpace(passwordHash) ? p.PasswordHash : passwordHash)
                        .SetProperty(p => p.AllowSendEmail, p => allowEmail.HasValue ? allowEmail.Value : p.AllowSendEmail),
                        ct);
            });

            return await GetUserByIdAsync(userId, ct: ct);
        }

        public async Task<User?> DeleteUserAsync(Guid userId, CancellationToken ct = default)
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await _db.Users
                    .Where(w => w.Id.Equals(userId))
                    .ExecuteUpdateAsync(e => e
                        .SetProperty(p => p.DeletedAt, p => DateTimeOffset.UtcNow), ct);
            });

            return await GetUserByIdAsync(userId, ct: ct);
        }

        public async Task<User?> RestoreUserAsync(Guid userId, CancellationToken ct = default)
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await _db.Users
                    .Where(w => w.Id.Equals(userId))
                    .ExecuteUpdateAsync(e => e
                        .SetProperty(p => p.DeletedAt, p => null), ct);
            });

            return await GetUserByIdAsync(userId, ct: ct);
        }
    }
}
