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

        public async Task<User> CreateUserAsync(string email, string password, string dispalyName, bool isAdmin = false, CancellationToken ct = default)
        {
            var user = new User
            {
                EmailLower = email.ToLowerInvariant(),
                PasswordHash = password.ToHash_SHA256(),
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
                throw new KnowException( "当前邮箱已经注册");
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

    }
}
