using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using food.Domain.Enum;
using food.Infrastructure.Database.SQL;
using Microsoft.EntityFrameworkCore;

namespace food.Infrastructure.Database.Repository
{
    public sealed class SpaceRepository : ISpaceRepository
    {
        private readonly AppDbContext _db;
        private readonly IUserRepository _userRepository;

        public SpaceRepository(AppDbContext db, IUserRepository userRepository)
        {
            _db = db;
            _userRepository = userRepository;
        }

        public async Task<List<Space>> GetSpaceListByLastIdAsync(int pageSize, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isDelete = null, Guid? theUserId = null, string search = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
                throw new ArgumentException($"pageSize is null, pageSize：{pageSize}", nameof(pageSize));

            if (lastCreateTime.HasValue != lastId.HasValue)
            {
                lastCreateTime = null;
                lastId = null;
            }

            var query = _db.Spaces.AsQueryable();

            if (theUserId != null)
            {
                var theUserSpaceId = _db.SpaceMembers.Where(w => w.UserId == theUserId && w.DeletedAt == null).Select(s => s.SpaceId);
                query = query.Where(w => theUserSpaceId.Contains(w.Id));
            }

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
                .Include(s => s.Creator)
                .Include(s => s.SpaceMembers.Where(m => m.DeletedAt == null))
                    .ThenInclude(m => m.User)
                .AsSplitQuery()
                .AsNoTrackingWithIdentityResolution()
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Take(pageSize)
                .ToListAsync(ct);
        }

        public async Task<Space> AddSpaceAsync(Guid userId, string Name, string Description, CancellationToken ct = default)
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            Space space = null!;

            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await _db.Database.BeginTransactionAsync(ct);

                space = new Space
                {
                    Id = Guid.NewGuid(),
                    Name = Name,
                    Description = Description,
                    CreatorId = userId
                };

                await _db.Spaces.AddAsync(space, ct);

                await _db.SpaceMembers.AddAsync(new SpaceMember
                {
                    Id = Guid.NewGuid(),
                    SpaceId = space.Id,
                    UserId = userId,
                    Role = UserRole.OWNER
                }, ct);

                await _db.SaveChangesAsync(ct);

                await tx.CommitAsync(ct);
            });

            return await GetSpaceByIdAsync(space.Id, ct);
        }

        public async Task<Space> GetSpaceByIdAsync(Guid spaceId, CancellationToken ct = default)
        {
            return await _db.Spaces
                .Include(s => s.Creator)
                .Include(s => s.SpaceMembers.Where(m => m.DeletedAt == null))
                    .ThenInclude(m => m.User)
                .AsSplitQuery()
                .AsNoTrackingWithIdentityResolution()
                .FirstOrDefaultAsync(f => f.Id.Equals(spaceId), ct);
        }

        public async Task<Space> ModifySpaceAsync(Guid spaceId, string Name, string Description, CancellationToken ct = default)
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await _db.Spaces
                    .Where(w => w.Id.Equals(spaceId))
                    .ExecuteUpdateAsync(e => e
                        .SetProperty(p => p.Name, p => string.IsNullOrWhiteSpace(Name) ? p.Name : Name)
                        .SetProperty(p => p.Description, p => Description), ct);
            });

            return await GetSpaceByIdAsync(spaceId, ct);
        }

        public async Task<Space> DeleteSpaceAsync(Guid spaceId, CancellationToken ct = default)
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await _db.Spaces
                    .Where(w => w.Id.Equals(spaceId) && w.DeletedAt == null)
                    .ExecuteUpdateAsync(e => e
                        .SetProperty(p => p.DeletedAt, p => DateTimeOffset.UtcNow), ct);
            });

            return await GetSpaceByIdAsync(spaceId, ct);
        }

        public async Task<Space> RestoreSpace(Guid spaceId, CancellationToken ct = default)
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await _db.Spaces
                    .Where(w => w.Id.Equals(spaceId) && w.DeletedAt != null)
                    .ExecuteUpdateAsync(e => e
                        .SetProperty(p => p.DeletedAt, p => null), ct);
            });

            return await GetSpaceByIdAsync(spaceId, ct);
        }
    }
}
