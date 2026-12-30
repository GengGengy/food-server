using food.Application.Contracts.Requests.Space;
using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using food.Domain.Enum;
using food.Domain.Exceptions;
using food.Infrastructure.Database.SQL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Xml.Linq;

namespace food.Infrastructure.Database.Repository
{
    public sealed class SpaceRepository : ISpaceRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<SpaceRepository> _logger;
        private readonly IUserRepository _userRepository;

        public SpaceRepository(AppDbContext db, ILogger<SpaceRepository> logger, IUserRepository userRepository)
        {
            _db = db;
            _logger = logger;
            _userRepository = userRepository;
        }

        public async Task<List<Space>> GetSpaceListByLastIdAsync(int pageSize, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isDelete = null, Guid? theUserId = null, string search = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
                throw new ArgumentException($"pageSize is null, pageSize：{pageSize}", nameof(pageSize));

            if (lastCreateTime.HasValue != lastId.HasValue)
            {
                _logger.LogWarning("GetUserListByLastId cursor不完整，忽略cursor: time={Time}, id={Id}", lastCreateTime, lastId);
                lastCreateTime = null;
                lastId = null;
            }

            _logger.LogInformation("GetSpaceListByLastId start: pageSize={PageSize}, search={Search}, isDelete={IsDelete}, userId={UserId}",
                pageSize, search, isDelete, theUserId);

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

            var spaceList = await query
                .Include(s => s.Creator)
                .Include(s => s.SpaceMembers.Where(m => m.DeletedAt == null))
                    .ThenInclude(m => m.User)
                .AsSplitQuery()
                .AsNoTrackingWithIdentityResolution()
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Take(pageSize)
                .ToListAsync(ct);

            _logger.LogInformation("GetSpaceListByLastId success: count={Count}", spaceList.Count);
            return spaceList;
        }

        public async Task<Space> AddSpaceAsync(Guid userId, string Name, string Description, CancellationToken ct = default)
        {
            _logger.LogInformation("AddSpaceAsync start: userId={UserId}, name={Name}", userId, Name);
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

            _logger.LogInformation("AddSpaceAsync committed: spaceId={SpaceId}, userId={UserId}", space.Id, userId);
            return await GetSpaceByIdAsync(space.Id, ct);
        }

        public async Task<Space> GetSpaceByIdAsync(Guid spaceId, CancellationToken ct = default)
        {
            _logger.LogInformation("GetSpaceByIdAsync start: spaceId={SpaceId}", spaceId);
            var space = await _db.Spaces
                .Include(s => s.Creator)
                .Include(s => s.SpaceMembers.Where(m => m.DeletedAt == null))
                    .ThenInclude(m => m.User)
                .AsSplitQuery()
                .AsNoTrackingWithIdentityResolution()
                .FirstOrDefaultAsync(f => f.Id.Equals(spaceId), ct);

            _logger.LogInformation("GetSpaceByIdAsync result: spaceId={SpaceId}, found={Found}", spaceId, space is not null);
            return space;
        }

        public async Task<Space> ModifySpaceAsync(Guid spaceId, string Name, string Description, CancellationToken ct = default)
        {
            _logger.LogInformation("ModifySpaceAsync start: spaceId={SpaceId}", spaceId);
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                var updateResult = await _db.Spaces
                    .Where(w => w.Id.Equals(spaceId))
                    .ExecuteUpdateAsync(e => e
                        .SetProperty(p => p.Name, p => string.IsNullOrWhiteSpace(Name) ? p.Name : Name)
                        .SetProperty(p => p.Description, p => Description), ct);
            });

            _logger.LogInformation("ModifySpaceAsync committed: spaceId={SpaceId}", spaceId);
            return await GetSpaceByIdAsync(spaceId, ct);
        }

        public async Task<Space> DeleteSpaceAsync(Guid spaceId, CancellationToken ct = default)
        {
            _logger.LogInformation("DeleteSpaceAsync start: spaceId={SpaceId}", spaceId);
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                var updateResult = await _db.Spaces
                    .Where(w => w.Id.Equals(spaceId) && w.DeletedAt == null)
                    .ExecuteUpdateAsync(e => e
                        .SetProperty(p => p.DeletedAt, p => DateTimeOffset.UtcNow), ct);
            });

            _logger.LogInformation("DeleteSpaceAsync committed: spaceId={SpaceId}", spaceId);
            return await GetSpaceByIdAsync(spaceId, ct);
        }

        public async Task<Space> RestoreSpace(Guid spaceId, CancellationToken ct = default)
        {
            _logger.LogInformation("RestoreSpace start: spaceId={SpaceId}", spaceId);
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                var updateResult = await _db.Spaces
                    .Where(w => w.Id.Equals(spaceId) && w.DeletedAt != null)
                    .ExecuteUpdateAsync(e => e
                        .SetProperty(p => p.DeletedAt, p => null), ct);
            });

            _logger.LogInformation("RestoreSpace committed: spaceId={SpaceId}", spaceId);
            return await GetSpaceByIdAsync(spaceId, ct);
        }
    }
}
