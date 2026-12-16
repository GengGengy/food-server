using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Repository
{
    public sealed class MessageRepository
    {
        private readonly ILogger<MessageRepository> _logger;
        private readonly AppDbContext _db;

        public MessageRepository(ILogger<MessageRepository> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }


    }
}
