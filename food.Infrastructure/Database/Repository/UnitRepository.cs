using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using food.Domain.Enum;
using Microsoft.EntityFrameworkCore;

namespace food.Infrastructure.Database.Repository
{
    public sealed class UnitRepository : IUnitRepository
    {
        private readonly AppDbContext _db;

        public UnitRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Unit>> GetUnitListByLastIdAsync(Guid spaceId, int pageSize, DateTimeOffset? lastCreateTime = null, Guid? lastId = null, bool? isDelete = null, string search = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
                throw new ArgumentException($"pageSize is null, pageSize：{pageSize}", nameof(pageSize));

            if (lastCreateTime.HasValue != lastId.HasValue)
            {
                lastCreateTime = null;
                lastId = null;
            }

            var query = _db.Units
                .AsNoTracking()
                .Where(w => w.SpaceId.Equals(spaceId));

            if (isDelete.HasValue)
            {
                query = isDelete.Value
                    ? query.Where(w => w.DeletedAt != null)
                    : query.Where(w => w.DeletedAt == null);
            }

            if (lastId.HasValue && lastCreateTime.HasValue)
            {
                query = query.Where(w =>
                    w.CreatedAt < lastCreateTime.Value || (w.CreatedAt == lastCreateTime && w.Id < lastId.Value));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(w => w.Name.Contains(search));
            }

            return await query
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Take(pageSize)
                .ToListAsync(ct);
        }

        public async Task<Unit> AddUnitAsync(Guid spaceId, string name, UnitKind unitKind, CancellationToken ct = default)
        {
            var unit = new Unit
            {
                SpaceId = spaceId,
                Name = name,
                Kind = unitKind
            };

            await _db.Units.AddAsync(unit, ct);
            await _db.SaveChangesAsync(ct);
            return unit;
        }

        public async Task<Unit?> DeleteUnitAsync(Guid unitId, CancellationToken ct = default)
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            var affected = 0;
            await strategy.ExecuteAsync(async () =>
            {
                affected = await _db.Units
                    .Where(w => w.Id.Equals(unitId) && w.DeletedAt == null)
                    .ExecuteUpdateAsync(e => e
                        .SetProperty(p => p.DeletedAt, p => DateTimeOffset.UtcNow), ct);
            });

            if (affected == 0)
                return null;

            return await _db.Units
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.Id.Equals(unitId), ct);
        }
    }
}
