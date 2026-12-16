using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Repository
{
    public sealed class SpaceRepository
    {
        private readonly ILogger<SpaceRepository> _logger;
        private readonly AppDbContext _db;

        public SpaceRepository(ILogger<SpaceRepository> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }
    }
}
