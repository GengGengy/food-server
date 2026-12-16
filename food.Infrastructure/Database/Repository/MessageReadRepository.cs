using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Repository
{
    public sealed class MessageReadRepository
    {
        private readonly ILogger<MessageReadRepository> _logger;
        private readonly AppDbContext _db;

        public MessageReadRepository(ILogger<MessageReadRepository> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }
    }
}
