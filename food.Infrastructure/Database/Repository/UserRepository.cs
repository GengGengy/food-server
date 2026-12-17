using food.Application.Contracts.Requests;
using food.Application.Expand;
using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using food.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace food.Infrastructure.Database.Repository
{
    //TODO 日志打点，优化代码
    public sealed class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<User> GetUserByEmail(string email, CancellationToken ct = default)
        {
            var emailLower = email.ToLowerInvariant();
            var user = await _db.Users.FirstOrDefaultAsync(f => emailLower.Equals(f.EmailLower));
            return user;
        }

        public async Task<User> GetUserById(Guid id, CancellationToken ct = default)
        {
            var user = await _db.Users.FirstOrDefaultAsync(f => id.Equals(f.Id));
            if (user == null) throw new KnowException( "当前用户不存在");
            return user;
        }

        public async Task<List<User>> GetUserListByLastIdAsync(int pageSize, DateTimeOffset? lastCreateTime = default, Guid? lastId = default, bool? isAdmin = null, bool? isDelete = null, CancellationToken ct = default)
        {
            if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));
            if ((lastCreateTime != default && lastId == default) || (lastCreateTime == default && lastId != default))
                throw new ArgumentOutOfRangeException($"{nameof(lastCreateTime)} or {nameof(lastId)}",
                    $"Both lastCreateTime and lastId must be provided together; providing only one is not allowed.");

            var query = _db.Users.AsQueryable();

            if (isAdmin.HasValue)
            {
                query = query.Where(w => w.IsAdmin == isAdmin);
            }

            if (isDelete.HasValue)
            {
                if (isDelete.Value)
                    query = query.Where(w => w.DeleteAt != null);
                else
                    query = query.Where(w => w.DeleteAt == null);
            }

            if (lastId.HasValue && lastCreateTime.HasValue)
            {
                query = query.Where(w =>
                    w.CreatedAt < lastCreateTime.Value || (w.CreatedAt == lastCreateTime && w.Id < lastId.Value));
            }

            var userList = await query
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();

            return userList;
        }

        public async Task<User> CreateUserAsync(string email, string password, string dispalyName, bool isAdmin = false, CancellationToken ct = default)
        {
            var user = new User
            {
                EmailLower = email.ToLowerInvariant(),
                PasswordHash = password,
                DisplayName = dispalyName,
                IsAdmin = isAdmin
            };

            await _db.Users.AddAsync(user);

            try
            {
                await _db.SaveChangesAsync();
                return user;
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException pgEx && pgEx.SqlState == "23505")
            {
                throw new KnowException("当前邮箱已经注册");
            }

        }

        public async Task<User> ModifyUserAsync(Guid userId, ModifyUserModel model, CancellationToken ct = default)
        {
            var user = await GetUserById(userId);
            if (!string.IsNullOrWhiteSpace(model.DisplayName))
                user.DisplayName = model.DisplayName.Trim();
            if (!string.IsNullOrWhiteSpace(model.Password))
                user.PasswordHash = model.Password.ToHash_SHA256();
            if (model.AllowEmail.HasValue)
            {
                user.AllowSendEmail = model.AllowEmail.Value;
            }

            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<User> DeleteUserAsync(Guid userId, CancellationToken ct = default)
        {
            if (userId == Guid.Empty)
                throw new KnowException("传入User不能为空。");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
            if (user is null)
                throw new KnowException("当前User不存在");

            if (user.DeleteAt is null)
            {
                user.DeleteAt = DateTimeOffset.UtcNow;
                await _db.SaveChangesAsync(ct);
            }

            return user;
        }

    }
}
