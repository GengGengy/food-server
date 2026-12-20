using food.Application.Infrastructure.Repository;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Repository
{
    public sealed class MessageRepository : IMessageRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<SpaceRepository> _logger;

        public MessageRepository(AppDbContext db, ILogger<SpaceRepository> logger)
        {
            _db = db;
            _logger = logger;
        }
    }
}
