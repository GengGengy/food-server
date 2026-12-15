using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Service
{
    public sealed class SpaceService : ISpaceService
    {
        private readonly ILogger<SpaceService> _logger;
        private readonly AppDbContext _db;

        public SpaceService(ILogger<SpaceService> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }
    }
}
