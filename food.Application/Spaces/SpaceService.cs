using food.Application.Contracts.Requests.Space;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.Space;
using food.Application.Expand;
using food.Application.Helper;
using food.Application.Infrastructure;
using food.Application.Infrastructure.Repository;
using food.Application.Messages;
using food.Domain.Entities;
using food.Domain.Enum;
using food.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using System.Net;

namespace food.Application.Spaces
{
    public class SpaceService : ISpaceService
    {
        private readonly ILogger<SpaceService> _logger;
        private readonly ISpaceRepository _spaceRepository;
        private readonly ICurrentUser _currentUser;
        private readonly ISpaceMemberRepository _spaceMemberRepository;
        private readonly IMessageService _messageService;

        public SpaceService(ILogger<SpaceService> logger, ISpaceRepository spaceRepository, ICurrentUser currentUser,
            ISpaceMemberRepository spaceMemberRepository, IMessageService messageService)
        {
            _logger = logger;
            _spaceRepository = spaceRepository;
            _currentUser = currentUser;
            _spaceMemberRepository = spaceMemberRepository;
            _messageService = messageService;
        }

        public async Task<CursorTimeIdPageResponse<SpaceResponse>> GetSpaceByPageAsync(int pageSize, string? search = null, string? cursor = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
                throw new KnowException($"无效的分页大小：{pageSize}");
            var (createTime, id) = CursorCodecHelper.TimeIdDecode(cursor);

            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            var resultList = await _spaceRepository.GetSpaceListByLastIdAsync(pageSize, createTime, id, false, currentIsAdmin ? null : currentUserId, search: search, ct: ct);

            var lastSpace = resultList.LastOrDefault();
            return new CursorTimeIdPageResponse<SpaceResponse>(
                resultList.Select(s => s.ToResponse(currentUserId, currentIsAdmin)), lastSpace?.CreatedAt, lastSpace?.Id);
        }

        public async Task<CursorTimeIdPageResponse<SpaceResponse>> GetTrashSpaceByPageAsync(int pageSize, string? search = null, string? cursor = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
                throw new KnowException($"无效的分页大小：{pageSize}");
            var (createTime, id) = CursorCodecHelper.TimeIdDecode(cursor);

            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            var resultList = await _spaceRepository.GetSpaceListByLastIdAsync(pageSize, createTime, id, currentIsAdmin ? null : true, currentIsAdmin ? null : currentUserId,
                search: search, ct: ct);

            var lastUser = resultList.LastOrDefault();
            return new CursorTimeIdPageResponse<SpaceResponse>(
                resultList.Select(s => s.ToResponse(currentUserId, currentIsAdmin)), lastUser?.CreatedAt, lastUser?.Id);
        }

        public async Task<SpaceResponse> GetSpaceDetailByIdAsync(Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            var space = await _spaceRepository.GetSpaceByIdAsync(spaceId, ct);
            if (space is null)
                throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

            return space.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<SpaceResponse> CreateSpaceAsync(CreateSpaceModel createSpaceModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;

            // AddSpaceAsync 内部在一个事务里插入 space 与 OWNER 成员，避免孤儿空间
            var space = await _spaceRepository.AddSpaceAsync(currentUserId, createSpaceModel.Name, createSpaceModel.Description, ct);
            if (space is null)
                throw new KnowException(HttpStatusCode.InternalServerError, "空间创建失败");

            return space.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<SpaceResponse> ModifySpaceAsync(Guid spaceId, ModifySpaceModel modifySpaceModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            var space = await _spaceRepository.ModifySpaceAsync(spaceId, modifySpaceModel.Name, modifySpaceModel.Description, ct);
            if (space is null)
                throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

            return space.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<SpaceResponse> DeleteSpaceAsync(Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            var space = await _spaceRepository.DeleteSpaceAsync(spaceId, ct);
            if (space is null)
                throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

            return space.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<SpaceResponse> RestoreSpaceAsync(Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            var space = await _spaceRepository.RestoreSpace(spaceId, ct);
            if (space is null)
                throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

            return space.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<CursorTimeIdPageResponse<SpaceMemberResponse>> GetSpaceMemberByPageAsync(int pageSize, Guid spaceId, string? search = null, string? cursor = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
                throw new KnowException($"无效的分页大小：{pageSize}");
            var (createTime, id) = CursorCodecHelper.TimeIdDecode(cursor);

            var currentUserId = _currentUser.Current().UserId;
            var resultList = await _spaceMemberRepository.GetSpaceMemberListByLastIdAsync(pageSize, spaceId, search ?? string.Empty, createTime, id, false, ct);
            var lastMember = resultList.LastOrDefault();

            var targetIds = resultList.Select(m => m.UserId).Distinct().ToList();
            var spaceMemberNotes = targetIds.Count == 0
                ? new List<SpaceMemberNote>()
                : await _spaceMemberRepository.GetSpaceMemberNoteBySpaceAndUserIdAsync(spaceId, currentUserId, ct, targetIds);

            return new CursorTimeIdPageResponse<SpaceMemberResponse>(
                resultList.Select(s => s.ToResponse(spaceMemberNotes)), lastMember?.CreatedAt, lastMember?.Id);
        }

        public async Task<SpaceMemberResponse> ModifySpaceMemberNoteAsync(Guid spaceId, Guid memberId, ModifySpaceMemberNoteModel modifySpaceMemberNoteModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var note = (modifySpaceMemberNoteModel.Note ?? string.Empty).Trim();
            if (note.Length > 20)
                throw new KnowException(HttpStatusCode.BadRequest, "别名最多20个字");

            var targetMember = await _spaceMemberRepository.GetSpaceMemberByIdAsync(spaceId, memberId, ct)
                ?? throw new KnowException(HttpStatusCode.NotFound, "空间成员不存在");
            if (targetMember.UserId == currentUserId)
                throw new KnowException(HttpStatusCode.BadRequest, "不能给自己设置别名");

            var spaceMember = await _spaceMemberRepository.ModifySpaceMemberNoteAsync(spaceId, memberId, currentUserId, note, ct);
            var memberNote = await _spaceMemberRepository.GetSpaceMemberNoteAsync(spaceId, currentUserId, spaceMember.UserId, ct);
            return spaceMember.ToResponse(memberNote);
        }

        public async Task<SpaceMemberResponse> ModifySpaceMemberPermissionAsync(Guid spaceId, Guid memberId, ModifySpaceMemberPermissionModel modifySpaceMemberPermissionModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var canManage = modifySpaceMemberPermissionModel.CanManage
                ?? throw new KnowException(HttpStatusCode.BadRequest, "请指定是否可管理空间");

            var space = await _spaceRepository.GetSpaceByIdAsync(spaceId, ct)
                ?? throw new KnowException(HttpStatusCode.NotFound, "空间不存在");
            var targetMember = await _spaceMemberRepository.GetSpaceMemberByIdAsync(spaceId, memberId, ct)
                ?? throw new KnowException(HttpStatusCode.NotFound, "空间成员不存在");

            var newRole = canManage ? UserRole.OWNER : UserRole.MEMBER;
            if (targetMember.Role != newRole && newRole == UserRole.MEMBER)
            {
                if (targetMember.UserId == space.CreatorId)
                    throw new KnowException(HttpStatusCode.BadRequest, "不能取消空间创建人的管理员权限");
                if (targetMember.Role == UserRole.OWNER && await _spaceMemberRepository.CountOwnersAsync(spaceId, ct) <= 1)
                    throw new KnowException(HttpStatusCode.BadRequest, "空间至少需要保留一位管理员");
            }

            var spaceMember = await _spaceMemberRepository.ModifySpaceMemberPermissionAsync(spaceId, memberId, canManage, ct);
            var memberNote = await _spaceMemberRepository.GetSpaceMemberNoteAsync(spaceId, currentUserId, spaceMember.UserId, ct);
            return spaceMember.ToResponse(memberNote);
        }

        public async Task<SpaceMemberResponse> DeleteSpaceMemberAsync(Guid spaceId, Guid memberId, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var space = await _spaceRepository.GetSpaceByIdAsync(spaceId, ct)
                ?? throw new KnowException(HttpStatusCode.NotFound, "空间不存在");
            var targetMember = await _spaceMemberRepository.GetSpaceMemberByIdAsync(spaceId, memberId, ct)
                ?? throw new KnowException(HttpStatusCode.NotFound, "空间成员不存在");

            if (targetMember.UserId == space.CreatorId)
                throw new KnowException(HttpStatusCode.BadRequest, "不能移除空间创建人");
            if (targetMember.Role == UserRole.OWNER && await _spaceMemberRepository.CountOwnersAsync(spaceId, ct) <= 1)
                throw new KnowException(HttpStatusCode.BadRequest, "空间至少需要保留一位管理员");

            var spaceMember = await _spaceMemberRepository.DeleteSpaceMemberAsync(spaceId, memberId, ct);
            var memberNote = await _spaceMemberRepository.GetSpaceMemberNoteAsync(spaceId, currentUserId, spaceMember.UserId, ct);

            // 通知被移除的成员（发送失败不影响移除结果）
            try
            {
                var spaceName = space.Name ?? "空间";
                var title = $"已被移出空间「{spaceName}」";
                var body = $"你已被管理员移出空间「{spaceName}」，将无法继续访问该空间内容。";
                await _messageService.SendSystemMessageAsync(currentUserId, new[] { spaceMember.UserId }, title, body, "/spaces", ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "DeleteSpaceMember notice failed: spaceId={SpaceId}, removedUserId={UserId}", spaceId, spaceMember.UserId);
            }

            return spaceMember.ToResponse(memberNote);
        }
    }
}
