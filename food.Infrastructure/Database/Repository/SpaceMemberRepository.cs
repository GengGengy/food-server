using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using food.Domain.Enum;
using food.Domain.Exceptions;
using food.Infrastructure.Database.SQL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;
using System.Net;

namespace food.Infrastructure.Database.Repository
{
    public sealed class SpaceMemberRepository : ISpaceMemberRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<SpaceMemberRepository> _logger;
        private readonly IUserRepository _userRepository;

        public SpaceMemberRepository(AppDbContext db, ILogger<SpaceMemberRepository> logger, IUserRepository userRepository)
        {
            _db = db;
            _logger = logger;
            _userRepository = userRepository;
        }

        public async Task<UserRole> GetSpaceMemberRoleBySpaceIdAndUserId(Guid spaceId, Guid userId, CancellationToken ct = default)
        {
            return await _db.SpaceMembers
                .Where(f => f.SpaceId.Equals(spaceId) && f.UserId.Equals(userId) && f.DeletedAt == null)
                .Select(s => s.Role)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<SpaceMember?> GetSpaceMemberByIdAsync(Guid spaceId, Guid spaceMemberId, CancellationToken ct = default)
        {
            return await _db.SpaceMembers
                .Include(m => m.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id.Equals(spaceMemberId) && m.SpaceId.Equals(spaceId) && m.DeletedAt == null, ct);
        }

        public async Task<int> CountOwnersAsync(Guid spaceId, CancellationToken ct = default)
        {
            return await _db.SpaceMembers.CountAsync(m =>
                m.SpaceId.Equals(spaceId) && m.DeletedAt == null && m.Role == UserRole.OWNER, ct);
        }

        public async Task<List<SpaceMember>> GetSpaceMemberListByLastIdAsync(int pageSize, Guid spaceId, string search, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isDelete = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
                throw new ArgumentException($"pageSize is null, pageSize：{pageSize}", nameof(pageSize));

            if (lastCreateTime.HasValue != lastId.HasValue)
            {
                lastCreateTime = null;
                lastId = null;
            }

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
                var userIdList = await _userRepository.GetUserIdsBySearchAsync(search, false, ct);
                query = query.Where(w => userIdList.Contains(w.UserId));
            }

            return await query
                .Include(s => s.User)
                .AsNoTracking()
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Take(pageSize)
                .ToListAsync(ct);
        }

        public async Task<List<Guid>> GetAllUserIdBySpaceIdSync(IEnumerable<Guid> spaceIds, CancellationToken ct = default)
        {
            var ids = spaceIds?.Where(id => id != Guid.Empty).Distinct().ToList() ?? new List<Guid>();

            return await _db.SpaceMembers
                .Where(w => w.DeletedAt == null
                    && ids.Contains(w.SpaceId)
                    && w.Space.DeletedAt == null
                    && w.User.DeletedAt == null)
                .Select(s => s.UserId)
                .Distinct()
                .ToListAsync(ct);
        }

        public async Task<SpaceMember> AddSpaceMemberAsync(Guid spaceId, Guid userId, UserRole userRole, CancellationToken ct = default)
        {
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

                    var existMember = await _db.SpaceMembers.FirstOrDefaultAsync(f => f.SpaceId.Equals(spaceId) && f.UserId.Equals(userId), ct);
                    if (existMember is not null)
                    {
                        // 重新加入时重置为本次传入的角色（避免恢复成以前的 OWNER）
                        existMember.DeletedAt = null;
                        existMember.Role = userRole;
                        await _db.SaveChangesAsync(ct);
                        memberId = existMember.Id;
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
                    }

                    await tx.CommitAsync(ct);
                });
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
            {
                // 并发唯一约束兜底，常规成员判重由 Application 层负责
                _logger.LogWarning(ex, "AddSpaceMember duplicate: spaceId={SpaceId}", spaceId);
                throw new KnowException(HttpStatusCode.Conflict, "用户已经存在于当前空间");
            }

            return await GetSpaceMemberByIdAsync(spaceId, memberId, ct)
                ?? throw new KnowException(HttpStatusCode.InternalServerError, "添加空间成员失败");
        }

        public async Task<SpaceMember> ModifySpaceMemberNoteAsync(Guid spaceId, Guid spaceMemberId, Guid authorId, string? note, CancellationToken ct = default)
        {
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

                var existingNote = await _db.SpaceMemberNotes
                    .FirstOrDefaultAsync(n => n.SpaceId.Equals(spaceId) && n.AuthorId.Equals(authorId) && n.TargetId.Equals(member.UserId), ct);

                if (string.IsNullOrWhiteSpace(normalizedNote))
                {
                    if (existingNote is not null)
                    {
                        _db.SpaceMemberNotes.Remove(existingNote);
                        await _db.SaveChangesAsync(ct);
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
                }
                else if (!string.Equals(existingNote.Note, normalizedNote, StringComparison.Ordinal))
                {
                    existingNote.Note = normalizedNote;
                    await _db.SaveChangesAsync(ct);
                }

                await tx.CommitAsync(ct);
            });

            return member!;
        }

        public async Task<SpaceMember> ModifySpaceMemberPermissionAsync(Guid spaceId, Guid spaceMemberId, bool canManage, CancellationToken ct = default)
        {
            SpaceMember? member = null;
            var strategy = _db.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await _db.Database.BeginTransactionAsync(ct);

                // 锁住空间行，串行化同一空间的权限变更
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
                    member.Role = newRole;
                    await _db.SaveChangesAsync(ct);
                }

                await tx.CommitAsync(ct);
            });

            return member!;
        }

        public async Task<SpaceMember> DeleteSpaceMemberAsync(Guid spaceId, Guid spaceMemberId, CancellationToken ct = default)
        {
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

                member.DeletedAt = DateTimeOffset.UtcNow;
                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            });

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
