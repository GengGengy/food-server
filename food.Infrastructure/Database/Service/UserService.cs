using food.Domain.Entities;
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

        public async Task<User> GetUserByEmail()
        {
            throw new NotImplementedException();
        }
    }
}
