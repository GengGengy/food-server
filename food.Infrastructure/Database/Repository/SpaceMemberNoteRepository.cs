using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Repository
{
    public sealed class SpaceMemberNoteRepository
    {
        private readonly ILogger<SpaceMemberNoteRepository> _logger;
        private readonly AppDbContext _db;

        public SpaceMemberNoteRepository(ILogger<SpaceMemberNoteRepository> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }
    }
}
