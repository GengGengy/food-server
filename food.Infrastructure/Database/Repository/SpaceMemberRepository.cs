using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Repository
{
    public sealed class SpaceMemberRepository
    {
        private readonly ILogger<SpaceMemberRepository> _logger;
        private readonly AppDbContext _db;

        public SpaceMemberRepository(ILogger<SpaceMemberRepository> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }
    }
}
