using food.Domain.Entities;
using food.Infrastructure.Expand;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Service
{
    public class UserService : IUserService
    {
        private readonly ILogger<UserService> _logger;
        private readonly AppDbContext _db;

        public UserService(ILogger<UserService> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public async Task<Guid> CreateUser(string email, string password, string dispalyName)
        {
            var user = new User
            {
                EmailLower = email.ToLowerInvariant(),
                PasswordHash = password.ToHash_SHA256(),
                DisplayName = dispalyName
            };

            var createUserResult = await _db.Users.AddAsync(user);

            var saveResult = await _db.SaveChangesAsync();

            return user.Id;
        }
    }
}
