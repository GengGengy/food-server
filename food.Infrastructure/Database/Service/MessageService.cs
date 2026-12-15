using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Service
{
    public sealed class MessageService : IMessageService
    {
        private readonly ILogger<MessageService> _logger;
        private readonly AppDbContext _db;

        public MessageService(ILogger<MessageService> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }


    }
}
