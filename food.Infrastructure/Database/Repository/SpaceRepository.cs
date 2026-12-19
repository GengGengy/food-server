using food.Application.Contracts.Requests.Space;
using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using food.Domain.Enum;
using food.Domain.Exceptions;
using food.Infrastructure.Database.SQL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace food.Infrastructure.Database.Repository
{
    public class SpaceRepository : ISpaceRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<SpaceRepository> _logger;

        public SpaceRepository(AppDbContext db, ILogger<SpaceRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<Space>> GetSpaceListByLastIdAsync(int pageSize, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isDelete = null, bool onlyTheUser = false, Guid theUserId = default, string search = null, CancellationToken ct = default)
        {
            if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));
            if ((lastCreateTime != default && lastId == default) || (lastCreateTime == default && lastId != default))
                throw new ArgumentOutOfRangeException($"{nameof(lastCreateTime)} or {nameof(lastId)}",
                    $"Both lastCreateTime and lastId must be provided together; providing only one is not allowed.");

            var query = _db.Spaces.AsQueryable();

            if (onlyTheUser)
            {
                var theUserSpaceId = _db.SpaceMembers.Where(w => w.UserId == theUserId).Select(s => s.SpaceId);
                query = query.Where(w => theUserSpaceId.Contains(w.Id));
            }

            if (isDelete.HasValue)
            {
                if (isDelete.Value)
                    query = query.Where(w => w.DeletedAt != null);
                else
                    query = query.Where(w => w.DeletedAt == null);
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

            var userList = await query
                .Include(u => u.Creator)
                .Include(s => s.SpaceMembers)
                    .ThenInclude(u => u.User).OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();

            return userList;
        }

        public async Task<Space> AddSpaceAsync(Guid userId, CreateSpaceModel createSpaceModel, CancellationToken ct = default)
        {
            var space = new Space
            {
                Id = Guid.NewGuid(),
                Name = createSpaceModel.Name,
                Description = createSpaceModel.Description,
                CreatorId = userId
            };

            await _db.Spaces.AddAsync(space, ct);
            await _db.SaveChangesAsync(ct);
            return space;
        }

        public async Task<Space> GetSpaceByIdAsync(Guid spaceId, CancellationToken ct = default)
        {
            var space = await _db.Spaces
                .Include(u => u.Creator)
                .Include(s => s.SpaceMembers)
                    .ThenInclude(u => u.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id.Equals(spaceId));
            return space;
        }
        
        public async Task<Space> ModifySpaceAsync(Guid spaceId, ModifySpaceModel modifySpaceModel, CancellationToken ct = default)
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            Space space = null;
            await strategy.ExecuteAsync(async () =>
            {
                using var tx = await _db.Database.BeginTransactionAsync(ct);

                space = await _db.Spaces.FromSqlRaw(SpaceSQL.SELECT_BY_ID_FOR_UPDATE, spaceId).FirstOrDefaultAsync(ct);
                if (space is null)
                    throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

                if (!string.IsNullOrWhiteSpace(modifySpaceModel.Name))
                {
                    space.Name = modifySpaceModel.Name;
                }

                if (!string.IsNullOrWhiteSpace(modifySpaceModel.Description))
                {
                    space.Description = modifySpaceModel.Description;
                }

                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            });

            // 修改后重新查询一次，返回包含 Creator / SpaceMembers 的完整最新数据
            return await GetSpaceByIdAsync(spaceId, ct);
        }

        public async Task<Space> DeleteSpaceAsync(Guid spaceId, CancellationToken ct = default)
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            Space space = null;
            await strategy.ExecuteAsync(async () =>
            {
                using var tx = await _db.Database.BeginTransactionAsync(ct);

                space = await _db.Spaces.FromSqlRaw(SpaceSQL.SELECT_BY_ID_FOR_UPDATE, spaceId).FirstOrDefaultAsync(ct);
                if (space is null)
                    throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

                if (space.DeletedAt is null)
                {
                    space.DeletedAt = DateTimeOffset.UtcNow;
                    await _db.SaveChangesAsync(ct);
                }
                await tx.CommitAsync(ct);
            });

            // 删除后重新查询一次，返回包含 Creator / SpaceMembers 的完整最新数据
            return await GetSpaceByIdAsync(spaceId, ct);
        }

        public async Task<Space> RestoreSpace(Guid spaceId, CancellationToken ct = default)
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            Space space = null;
            await strategy.ExecuteAsync(async () =>
            {
                using var tx = await _db.Database.BeginTransactionAsync(ct);

                space = await _db.Spaces.FromSqlRaw(SpaceSQL.SELECT_BY_ID_FOR_UPDATE, spaceId).FirstOrDefaultAsync(ct);
                if (space is null)
                    throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

                if (space.DeletedAt is not null)
                {
                    space.DeletedAt = null;
                    await _db.SaveChangesAsync(ct);
                }
                await tx.CommitAsync(ct);
            });

            // 恢复后重新查询一次，返回包含 Creator / SpaceMembers 的完整最新数据
            return await GetSpaceByIdAsync(spaceId, ct);
        }

        public async Task<UserRole> GetSpaceMemberRoleBySpaceIdAndUserId(Guid spaceId, Guid userId, CancellationToken ct = default)
        {
            var userRole = await _db.SpaceMembers
                .Where(f => f.SpaceId.Equals(spaceId) && f.UserId.Equals(userId))
                .Select(s => s.Role)
                .FirstOrDefaultAsync();
            return userRole;
        }

        public async Task<SpaceMember> AddSpaceMemberAsync(Guid spaceId, Guid userId, UserRole userRole, CancellationToken ct = default)
        {
            var spaceMember = new SpaceMember
            {
                Id = Guid.NewGuid(),
                SpaceId = spaceId,
                UserId = userId,
                Role = userRole
            };
            await _db.SpaceMembers.AddAsync(spaceMember, ct);
            await _db.SaveChangesAsync(ct);
            return spaceMember;
        }
    }
}
