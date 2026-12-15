using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Service
{
    public sealed class MessageReadService : IMessageReadService
    {
        private readonly ILogger<MessageReadService> _logger;
        private readonly AppDbContext _db;

        public MessageReadService(ILogger<MessageReadService> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }
    }
}
