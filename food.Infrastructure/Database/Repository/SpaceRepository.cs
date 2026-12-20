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

namespace food.Infrastructure.Database.Repository
{
    public class SpaceRepository : ISpaceRepository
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
            {
                _logger.LogWarning("GetSpaceListByLastId pageSize无效: {PageSize}，使用默认值20", pageSize);
                pageSize = 20;
            }
            if ((lastCreateTime != null && lastId == null) || (lastCreateTime == null && lastId != null) || (lastCreateTime != default && lastId == default) || (lastCreateTime == default && lastId != default))
            {
                _logger.LogWarning("GetSpaceListByLastId cursor不完整，忽略cursor: time={Time}, id={Id}", lastCreateTime, lastId);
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

            // 拆分查询：避免 SpaceMembers 一对多 JOIN 放大主表行数，保证 Take(pageSize) 作用于空间表本身
            var spaceList = await query
                .Include(s => s.Creator)
                .Include(s => s.SpaceMembers)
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

        public async Task<Space> AddSpaceAsync(Guid userId, CreateSpaceModel createSpaceModel, CancellationToken ct = default)
        {
            _logger.LogInformation("AddSpaceAsync start: userId={UserId}, name={Name}", userId, createSpaceModel.Name);
            var strategy = _db.Database.CreateExecutionStrategy();
            Space space = null!;

            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await _db.Database.BeginTransactionAsync(ct);

                space = new Space
                {
                    Id = Guid.NewGuid(),
                    Name = createSpaceModel.Name,
                    Description = createSpaceModel.Description,
                    CreatorId = userId
                };

                await _db.Spaces.AddAsync(space, ct);

                if (space.Id == default)
                    throw new KnowException(HttpStatusCode.InternalServerError, "空间创建失败");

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
                .Include(s => s.SpaceMembers)
                    .ThenInclude(m => m.User)
                .AsSplitQuery()
                .AsNoTrackingWithIdentityResolution()
                .FirstOrDefaultAsync(f => f.Id.Equals(spaceId), ct);

            _logger.LogInformation("GetSpaceByIdAsync result: spaceId={SpaceId}, found={Found}", spaceId, space is not null);
            return space;
        }

        public async Task<Space> ModifySpaceAsync(Guid spaceId, ModifySpaceModel modifySpaceModel, CancellationToken ct = default)
        {
            _logger.LogInformation("ModifySpaceAsync start: spaceId={SpaceId}", spaceId);
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await _db.Database.BeginTransactionAsync(ct);

                var space = await _db.Spaces.FromSqlRaw(SpaceSQL.SELECT_BY_ID_FOR_UPDATE, spaceId).FirstOrDefaultAsync(ct);
                if (space is null)
                    throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

                if (!string.IsNullOrWhiteSpace(modifySpaceModel.Name))
                {
                    space.Name = modifySpaceModel.Name;
                }

                // null 表示不修改；空字符串表示清空描述
                if (modifySpaceModel.Description is not null)
                {
                    space.Description = modifySpaceModel.Description;
                }

                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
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
                await using var tx = await _db.Database.BeginTransactionAsync(ct);

                var space = await _db.Spaces.FromSqlRaw(SpaceSQL.SELECT_BY_ID_FOR_UPDATE, spaceId).FirstOrDefaultAsync(ct);
                if (space is null)
                    throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

                if (space.DeletedAt is null)
                {
                    space.DeletedAt = DateTimeOffset.UtcNow;
                    await _db.SaveChangesAsync(ct);
                }
                await tx.CommitAsync(ct);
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
                await using var tx = await _db.Database.BeginTransactionAsync(ct);

                var space = await _db.Spaces.FromSqlRaw(SpaceSQL.SELECT_BY_ID_FOR_UPDATE, spaceId).FirstOrDefaultAsync(ct);
                if (space is null)
                    throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

                if (space.DeletedAt is not null)
                {
                    space.DeletedAt = null;
                    await _db.SaveChangesAsync(ct);
                }
                await tx.CommitAsync(ct);
            });

            _logger.LogInformation("RestoreSpace committed: spaceId={SpaceId}", spaceId);
            return await GetSpaceByIdAsync(spaceId, ct);
        }

        public async Task<UserRole> GetSpaceMemberRoleBySpaceIdAndUserId(Guid spaceId, Guid userId, CancellationToken ct = default)
        {
            _logger.LogInformation("GetSpaceMemberRole start: spaceId={SpaceId}, userId={UserId}", spaceId, userId);
            var userRole = await _db.SpaceMembers
                .Where(f => f.SpaceId.Equals(spaceId) && f.UserId.Equals(userId) && f.DeletedAt == null)
                .Select(s => s.Role)
                .FirstOrDefaultAsync(ct);

            _logger.LogInformation("GetSpaceMemberRole result: spaceId={SpaceId}, userId={UserId}, role={Role}", spaceId, userId, userRole);
            return userRole;
        }

        public async Task<List<SpaceMember>> GetSpaceMemberListByLastIdAsync(int pageSize, Guid spaceId, string search, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isDelete = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
            {
                _logger.LogWarning("GetSpaceMemberListByLastIdAsync pageSize无效: {PageSize}，使用默认值20", pageSize);
                pageSize = 20;
            }
            if ((lastCreateTime != null && lastId == null) || (lastCreateTime == null && lastId != null) || (lastCreateTime != default && lastId == default) || (lastCreateTime == default && lastId != default))
            {
                _logger.LogWarning("GetSpaceMemberListByLastIdAsync cursor不完整，忽略cursor: time={Time}, id={Id}", lastCreateTime, lastId);
                lastCreateTime = null;
                lastId = null;
            }

            _logger.LogInformation("GetSpaceMemberListByLastIdAsync start: pageSize={PageSize}, search={Search}, isDelete={IsDelete}",
                pageSize, search, isDelete);

            var query = _db.SpaceMembers.AsQueryable();
            query = query.Where(w => w.SpaceId.Equals(spaceId));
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
                var userIdList = await _userRepository.GetUserIdsBySearchAsync(search, ct);
                query = query.Where(w => userIdList.Contains(w.UserId));
            }

            var spaceMembers = await query
                .Include(s => s.User)
                .Include(s => s.Space)
                .AsNoTracking()
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Take(pageSize)
                .ToListAsync(ct);

            _logger.LogInformation("GetSpaceMemberListByLastIdAsync success: count={Count}", spaceMembers.Count);
            return spaceMembers;
        }

        public async Task<SpaceMember> AddSpaceMemberAsync(Guid spaceId, Guid userId, UserRole userRole, CancellationToken ct = default)
        {
            _logger.LogInformation("AddSpaceMemberAsync start: spaceId={SpaceId}, userId={UserId}, role={Role}", spaceId, userId, userRole);
            var existMember = await _db.SpaceMembers.FirstOrDefaultAsync(f => f.SpaceId.Equals(spaceId) && userId.Equals(userId), ct);
            if(existMember is not null)
            {
                if(existMember.DeletedAt != null)
                {
                    existMember.DeletedAt = null;
                    await _db.SaveChangesAsync(ct);
                    _logger.LogInformation("RestoreSpaceMemberAsync success: memberId={MemberId}", existMember.Id);
                    return existMember;
                }
                else
                {
                    throw new KnowException($"用户已经存在于当前空间");
                }
            }
            else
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

                _logger.LogInformation("AddSpaceMemberAsync success: memberId={MemberId}", spaceMember.Id);
                return spaceMember;
            }
        }

        public async Task<SpaceMember> ModifySpaceMemberAsync(Guid authorId, Guid spaceMemberId, string note, bool? canManage = null, CancellationToken ct = default)
        {
            SpaceMember spaceMember = null;
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                using var tx = await _db.Database.BeginTransactionAsync(ct);
                spaceMember = await _db.SpaceMembers.FirstOrDefaultAsync(f => f.Id.Equals(spaceMemberId), ct);
                if (spaceMember == null)
                    throw new KnowException($"当前要修改的空间成员不存在");

                if (canManage.HasValue)
                {
                    spaceMember.Role = canManage.Value ? UserRole.OWNER : UserRole.MEMBER;
                }

                var spaceMemberNote = await _db.SpaceMemberNotes.FirstOrDefaultAsync(f => f.SpaceId.Equals(spaceMember.SpaceId)
                    && f.AuthorId.Equals(authorId) && f.TargetId.Equals(spaceMember.UserId), ct);
                if (spaceMemberNote == null)
                {
                    if (!string.IsNullOrWhiteSpace(note))
                    {
                        var newSpaceMemberNote = new SpaceMemberNote
                        {
                            SpaceId = spaceMember.SpaceId,
                            AuthorId = authorId,
                            TargetId = spaceMember.UserId,
                            Note = note
                        };
                        var addResult = await _db.SpaceMemberNotes.AddAsync(newSpaceMemberNote, ct);
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(note))
                    {
                        spaceMemberNote.Note = note;
                    }
                    else
                    {
                        var deleteResult = _db.SpaceMemberNotes.Remove(spaceMemberNote);
                    }
                }
                await _db.SaveChangesAsync();
                await tx.CommitAsync();
            });
            return spaceMember;
        }

        public async Task<SpaceMember> DeleteSpaceMemberAsync(Guid spaceMemberId, CancellationToken ct = default)
        {
            var spaceMember = await _db.SpaceMembers.FirstOrDefaultAsync(f => f.Id.Equals(spaceMemberId), ct);
            if (spaceMember is null)
                throw new KnowException($"空间成员不存在");
            spaceMember.DeletedAt = DateTimeOffset.UtcNow;
            var saveResult = await _db.SaveChangesAsync();
            return spaceMember;
        }

        public async Task<List<SpaceMemberNote>> GetSpaceMemberNoteBySpaceAndUserIdAsync(Guid spaceId, Guid authorId, CancellationToken ct = default)
        {
            var spaceMemberNotes = await _db.SpaceMemberNotes
                .Where(w => w.SpaceId.Equals(spaceId) && w.AuthorId.Equals(authorId))
                .Include(i => i.Author)
                .Include(i => i.Space)
                .AsNoTracking()
                .ToListAsync(ct);
            return spaceMemberNotes;
        }
    }
}