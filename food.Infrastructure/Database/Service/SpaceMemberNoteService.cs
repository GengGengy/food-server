using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Service
{
    public sealed class SpaceMemberNoteService : ISpaceMemberNoteService
    {
        private readonly ILogger<SpaceMemberNoteService> _logger;
        private readonly AppDbContext _db;

        public SpaceMemberNoteService(ILogger<SpaceMemberNoteService> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }
    }
}
