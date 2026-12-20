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

            _logger.LogInformation("GetSpaceMemberListByLastIdAsync start: spaceId={SpaceId}, pageSize={PageSize}, search={Search}, isDelete={IsDelete}",
                spaceId, pageSize, search, isDelete);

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
                .AsNoTracking()
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Take(pageSize)
                .ToListAsync(ct);

            _logger.LogInformation("GetSpaceMemberListByLastIdAsync success: count={Count}", spaceMembers.Count);
            return spaceMembers;
        }

        private async Task<SpaceMember?> GetSpaceMemberByIdAsync(Guid spaceId, Guid spaceMemberId, CancellationToken ct = default)
        {
            return await _db.SpaceMembers
                .Include(m => m.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id.Equals(spaceMemberId) && m.SpaceId.Equals(spaceId) && m.DeletedAt == null, ct);
        }

        public async Task<List<Guid>> GetAllUserIdBySpaceIdSync(IEnumerable<Guid> spaceIds, CancellationToken ct = default)
        {
            var ids = spaceIds?.Where(id => id != Guid.Empty).Distinct().ToList() ?? new List<Guid>();
            if (ids.Count == 0)
                return new List<Guid>();

            var userIds = await _db.SpaceMembers
                .Where(w => w.DeletedAt == null
                    && ids.Contains(w.SpaceId)
                    && w.Space.DeletedAt == null
                    && w.User.DeletedAt == null)
                .Select(s => s.UserId)
                .Distinct()
                .ToListAsync(ct);

            _logger.LogInformation("GetAllUserIdBySpaceIdSync success: spaceCount={SpaceCount}, userCount={UserCount}",
                ids.Count, userIds.Count);
            return userIds;
        }

        public async Task<SpaceMember> AddSpaceMemberAsync(Guid spaceId, Guid userId, UserRole userRole, CancellationToken ct = default)
        {
            _logger.LogInformation("AddSpaceMemberAsync start: spaceId={SpaceId}, userId={UserId}, role={Role}", spaceId, userId, userRole);
            if (userId == Guid.Empty)
                throw new KnowException(HttpStatusCode.BadRequest, "用户不能为空");

            var strategy = _db.Database.CreateExecutionStrategy();
            Guid memberId = Guid.Empty;

            try
            {
                await strategy.ExecuteAsync(async () =>
                {
                    await using var tx = await _db.Database.BeginTransactionAsync(ct);

                    // 锁住空间行，避免与空间删除/恢复并发
                    var space = await _db.Spaces.FromSqlRaw(SpaceSQL.SELECT_BY_ID_FOR_UPDATE, spaceId).FirstOrDefaultAsync(ct);
                    if (space is null)
                        throw new KnowException(HttpStatusCode.NotFound, "空间不存在");
                    if (space.DeletedAt is not null)
                        throw new KnowException(HttpStatusCode.BadRequest, "空间已删除，不能添加成员");

                    var userExist = await _db.Users.AnyAsync(u => u.Id.Equals(userId) && u.DeletedAt == null, ct);
                    if (!userExist)
                        throw new KnowException(HttpStatusCode.NotFound, "用户不存在");

                    var existMember = await _db.SpaceMembers.FirstOrDefaultAsync(f => f.SpaceId.Equals(spaceId) && f.UserId.Equals(userId), ct);
                    if (existMember is not null)
                    {
                        if (existMember.DeletedAt is null)
                            throw new KnowException(HttpStatusCode.Conflict, "用户已经存在于当前空间");

                        // 重新加入时重置为本次传入的角色（避免恢复成以前的 OWNER）
                        existMember.DeletedAt = null;
                        existMember.Role = userRole;
                        await _db.SaveChangesAsync(ct);
                        memberId = existMember.Id;
                        _logger.LogInformation("RestoreSpaceMember success: memberId={MemberId}, role={Role}", existMember.Id, userRole);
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
                        memberId = spaceMember.Id;
                        _logger.LogInformation("AddSpaceMember success: memberId={MemberId}", spaceMember.Id);
                    }

                    await tx.CommitAsync(ct);
                });
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
            {
                _logger.LogWarning(ex, "AddSpaceMember duplicate: spaceId={SpaceId}, userId={UserId}", spaceId, userId);
                throw new KnowException(HttpStatusCode.Conflict, "用户已经存在于当前空间");
            }

            var result = await GetSpaceMemberByIdAsync(spaceId, memberId, ct);
            if (result is null)
                throw new KnowException(HttpStatusCode.InternalServerError, "添加空间成员失败");

            _logger.LogInformation("AddSpaceMemberAsync success: spaceId={SpaceId}, memberId={MemberId}", spaceId, result.Id);
            return result;
        }

        public async Task<SpaceMember> ModifySpaceMemberNoteAsync(Guid spaceId, Guid spaceMemberId, Guid authorId, string? note, CancellationToken ct = default)
        {
            _logger.LogInformation("ModifySpaceMemberNoteAsync start: spaceId={SpaceId}, memberId={MemberId}, authorId={AuthorId}",
                spaceId, spaceMemberId, authorId);

            var normalizedNote = note?.Trim();
            SpaceMember? member = null;
            var strategy = _db.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await _db.Database.BeginTransactionAsync(ct);

                member = await _db.SpaceMembers
                    .Include(m => m.User)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(m => m.Id.Equals(spaceMemberId) && m.SpaceId.Equals(spaceId) && m.DeletedAt == null, ct);
                if (member is null)
                    throw new KnowException(HttpStatusCode.NotFound, "空间成员不存在");

                // 不允许给自己设置别名
                if (member.UserId.Equals(authorId))
                    throw new KnowException(HttpStatusCode.BadRequest, "不能给自己设置别名");

                if (normalizedNote is { Length: > 20 })
                    throw new KnowException(HttpStatusCode.BadRequest, "别名最多20个字");

                var existingNote = await _db.SpaceMemberNotes
                    .FirstOrDefaultAsync(n => n.SpaceId.Equals(spaceId) && n.AuthorId.Equals(authorId) && n.TargetId.Equals(member.UserId), ct);

                if (string.IsNullOrWhiteSpace(normalizedNote))
                {
                    if (existingNote is not null)
                    {
                        _db.SpaceMemberNotes.Remove(existingNote);
                        await _db.SaveChangesAsync(ct);
                        _logger.LogInformation("ModifySpaceMemberNote removed: spaceId={SpaceId}, memberId={MemberId}, authorId={AuthorId}",
                            spaceId, spaceMemberId, authorId);
                    }
                }
                else if (existingNote is null)
                {
                    await _db.SpaceMemberNotes.AddAsync(new SpaceMemberNote
                    {
                        Id = Guid.NewGuid(),
                        SpaceId = spaceId,
                        AuthorId = authorId,
                        TargetId = member.UserId,
                        Note = normalizedNote
                    }, ct);
                    await _db.SaveChangesAsync(ct);
                    _logger.LogInformation("ModifySpaceMemberNote created: spaceId={SpaceId}, memberId={MemberId}, authorId={AuthorId}",
                        spaceId, spaceMemberId, authorId);
                }
                else if (!string.Equals(existingNote.Note, normalizedNote, StringComparison.Ordinal))
                {
                    existingNote.Note = normalizedNote;
                    await _db.SaveChangesAsync(ct);
                    _logger.LogInformation("ModifySpaceMemberNote updated: spaceId={SpaceId}, memberId={MemberId}, authorId={AuthorId}",
                        spaceId, spaceMemberId, authorId);
                }

                await tx.CommitAsync(ct);
            });

            _logger.LogInformation("ModifySpaceMemberNoteAsync success: spaceId={SpaceId}, memberId={MemberId}", spaceId, spaceMemberId);
            return member!;
        }

        public async Task<SpaceMember> ModifySpaceMemberPermissionAsync(Guid spaceId, Guid spaceMemberId, bool canManage, CancellationToken ct = default)
        {
            _logger.LogInformation("ModifySpaceMemberPermissionAsync start: spaceId={SpaceId}, memberId={MemberId}, canManage={CanManage}",
                spaceId, spaceMemberId, canManage);

            SpaceMember? member = null;
            var strategy = _db.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await _db.Database.BeginTransactionAsync(ct);

                // 锁住空间行，串行化同一空间的权限变更，避免并发降级后没有 OWNER
                var space = await _db.Spaces.FromSqlRaw(SpaceSQL.SELECT_BY_ID_FOR_UPDATE, spaceId).FirstOrDefaultAsync(ct);
                if (space is null)
                    throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

                member = await _db.SpaceMembers
                    .Include(m => m.User)
                    .FirstOrDefaultAsync(m => m.Id.Equals(spaceMemberId) && m.SpaceId.Equals(spaceId) && m.DeletedAt == null, ct);
                if (member is null)
                    throw new KnowException(HttpStatusCode.NotFound, "空间成员不存在");

                var newRole = canManage ? UserRole.OWNER : UserRole.MEMBER;
                if (member.Role != newRole)
                {
                    if (newRole == UserRole.MEMBER)
                    {
                        if (member.UserId.Equals(space.CreatorId))
                            throw new KnowException(HttpStatusCode.BadRequest, "不能取消空间创建人的管理员权限");

                        if (member.Role == UserRole.OWNER)
                        {
                            var ownerCount = await _db.SpaceMembers.CountAsync(m =>
                                m.SpaceId.Equals(spaceId) && m.DeletedAt == null && m.Role == UserRole.OWNER, ct);
                            if (ownerCount <= 1)
                                throw new KnowException(HttpStatusCode.BadRequest, "空间至少需要保留一位管理员");
                        }
                    }

                    member.Role = newRole;
                    await _db.SaveChangesAsync(ct);
                    _logger.LogInformation("ModifySpaceMemberPermission changed: spaceId={SpaceId}, memberId={MemberId}, role={Role}",
                        spaceId, spaceMemberId, newRole);
                }

                await tx.CommitAsync(ct);
            });

            _logger.LogInformation("ModifySpaceMemberPermissionAsync success: spaceId={SpaceId}, memberId={MemberId}", spaceId, spaceMemberId);
            return member!;
        }

        public async Task<SpaceMember> DeleteSpaceMemberAsync(Guid spaceId, Guid spaceMemberId, CancellationToken ct = default)
        {
            _logger.LogInformation("DeleteSpaceMemberAsync start: spaceId={SpaceId}, memberId={MemberId}", spaceId, spaceMemberId);
            SpaceMember? member = null;
            var strategy = _db.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await _db.Database.BeginTransactionAsync(ct);

                // 锁住空间行，避免并发移除多个 OWNER
                var space = await _db.Spaces.FromSqlRaw(SpaceSQL.SELECT_BY_ID_FOR_UPDATE, spaceId).FirstOrDefaultAsync(ct);
                if (space is null)
                    throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

                member = await _db.SpaceMembers
                    .Include(m => m.User)
                    .FirstOrDefaultAsync(m => m.Id.Equals(spaceMemberId) && m.SpaceId.Equals(spaceId) && m.DeletedAt == null, ct);
                if (member is null)
                    throw new KnowException(HttpStatusCode.NotFound, "空间成员不存在");

                if (member.UserId.Equals(space.CreatorId))
                    throw new KnowException(HttpStatusCode.BadRequest, "不能移除空间创建人");

                if (member.Role == UserRole.OWNER)
                {
                    var ownerCount = await _db.SpaceMembers.CountAsync(m =>
                        m.SpaceId.Equals(spaceId) && m.DeletedAt == null && m.Role == UserRole.OWNER, ct);
                    if (ownerCount <= 1)
                        throw new KnowException(HttpStatusCode.BadRequest, "空间至少需要保留一位管理员");
                }

                member.DeletedAt = DateTimeOffset.UtcNow;
                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            });

            _logger.LogInformation("DeleteSpaceMemberAsync success: spaceId={SpaceId}, memberId={MemberId}", spaceId, spaceMemberId);
            return member!;
        }

        public async Task<List<SpaceMemberNote>> GetSpaceMemberNoteBySpaceAndUserIdAsync(Guid spaceId, Guid authorId, CancellationToken ct = default, IEnumerable<Guid>? targetIds = null)
        {
            var query = _db.SpaceMemberNotes
                .AsNoTracking()
                .Where(w => w.SpaceId.Equals(spaceId) && w.AuthorId.Equals(authorId));

            if (targetIds is not null)
            {
                var ids = targetIds.Distinct().ToList();
                if (ids.Count == 0)
                    return new List<SpaceMemberNote>();
                query = query.Where(w => ids.Contains(w.TargetId));
            }

            return await query.ToListAsync(ct);
        }

        public async Task<SpaceMemberNote?> GetSpaceMemberNoteAsync(Guid spaceId, Guid authorId, Guid targetId, CancellationToken ct = default)
        {
            return await _db.SpaceMemberNotes
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.SpaceId.Equals(spaceId) && w.AuthorId.Equals(authorId) && w.TargetId.Equals(targetId), ct);
        }
    }
}
