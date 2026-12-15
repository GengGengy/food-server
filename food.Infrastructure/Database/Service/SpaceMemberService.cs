using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Service
{
    public sealed class SpaceMemberService : ISpaceMemberService
    {
        private readonly ILogger<SpaceMemberService> _logger;
        private readonly AppDbContext _db;

        public SpaceMemberService(ILogger<SpaceMemberService> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }
    }
}
