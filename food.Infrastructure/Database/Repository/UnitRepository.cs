using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using food.Domain.Enum;
using food.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Repository
{
    //TODO 优化代码、sql、日志

    public sealed class UnitRepository : IUnitRepository
    {
        private readonly ILogger<UnitRepository> _logger;
        private readonly AppDbContext _db;

        public UnitRepository(ILogger<UnitRepository> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public async Task<List<Unit>> GetUnitListByLastIdAsync(Guid spaceId, int pageSize, DateTimeOffset? lastCreateTime = null, Guid? lastId = null, bool? isDelete = null, string search = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
            {
                _logger.LogWarning("GetUnitListByLastIdAsync pageSize无效: {PageSize}，使用默认值20", pageSize);
                pageSize = 20;
            }
            if ((lastCreateTime != null && lastId == null) || (lastCreateTime == null && lastId != null) || (lastCreateTime != default && lastId == default) || (lastCreateTime == default && lastId != default))
            {
                _logger.LogWarning("GetUnitListByLastIdAsync cursor不完整，忽略cursor: time={Time}, id={Id}", lastCreateTime, lastId);
                lastCreateTime = null;
                lastId = null;
            }

            _logger.LogInformation("GetUnitListByLastIdAsync start: pageSize={PageSize}, search={Search}, isDelete={IsDelete}",
                pageSize, search, isDelete);

            var query = _db.Units.AsQueryable();

            query = query.Where(w => w.SpaceId.Equals(spaceId));

            if (isDelete.HasValue)
                query = isDelete.Value ? query.Where(w => w.DeletedAt != null) : query.Where(w => w.DeletedAt == null);

            if (lastId.HasValue && lastCreateTime.HasValue)
            {
                query = query.Where(w =>
                    w.CreatedAt < lastCreateTime.Value || (w.CreatedAt == lastCreateTime && w.Id < lastId.Value));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(w => w.Name.Contains(search));
            }

            var unitList = await query
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(ct);

            _logger.LogInformation("GetUnitListByLastIdAsync success: count={Count}", unitList.Count);
            return unitList;
        }

        public async Task<Unit> AddUnitAsync(Guid spaceId, string name, UnitKind unitKind, CancellationToken ct = default)
        {
            var unit = new Unit
            {
                SpaceId = spaceId,
                Name = name,
                Kind = unitKind
            };

            var addResult = await _db.Units.AddAsync(unit, ct);
            var savaResult = await _db.SaveChangesAsync(ct);
            return unit;
        }

        public async Task<Unit> DeleteUnitAsync(Guid unitId, CancellationToken ct = default)
        {
            var unit = await _db.Units.FirstOrDefaultAsync(f => f.Id.Equals(unitId) && f.DeletedAt != null);
            if (unit == null)
                throw new KnowException("当前单位不存在或已经被删除");

            unit.DeletedAt = DateTimeOffset.UtcNow;

            var updateResult = await _db.SaveChangesAsync(ct);

            return unit;
        }
    }
}
