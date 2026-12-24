using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using food.Domain.Enum;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Repository
{
    public sealed class UnitRepository : IUnitRepository
    {
        private readonly ILogger<UnitRepository> _logger;
        private readonly AppDbContext _db;

        public UnitRepository(ILogger<UnitRepository> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public async Task<List<Unit>> GetUnitListByLastIdAsync(Guid spaceIdint, int pageSize, DateTimeOffset? lastCreateTime = null, Guid? lastId = null, bool? isDelete = null, string search = null, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<Unit> AddUnitAsync(string name, UnitKind unitKind, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<Unit> DeleteUnitAsync(Guid unitId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
