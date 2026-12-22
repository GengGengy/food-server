using food.Application.Contracts.Requests.Space;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.Space;
using food.Application.Expand;
using food.Application.Helper;
using food.Application.Infrastructure;
using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using food.Domain.Enum;
using food.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;

namespace food.Application.Spaces
{
    public class SpaceService : ISpaceService
    {
        private const int DefaultPageSize = 20;

        private readonly ILogger<SpaceService> _logger;
        private readonly ISpaceRepository _spaceRepository;
        private readonly ICurrentUser _currentUser;
        private readonly ISpaceMemberRepository _spaceMemberRepository;

        public SpaceService(ILogger<SpaceService> logger, ISpaceRepository spaceRepository, ICurrentUser currentUser, ISpaceMemberRepository spaceMemberRepository)
        {
            _logger = logger;
            _spaceRepository = spaceRepository;
            _currentUser = currentUser;
            _spaceMemberRepository = spaceMemberRepository;
        }

        private (DateTimeOffset? createTime, Guid? id) DecodeCursor(string? cursor)
        {
            if (string.IsNullOrWhiteSpace(cursor)) return (null, null);
            try
            {
                return CursorCodecHelper.TimeIdDecode(cursor);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "非法游标，已忽略: cursor={Cursor}", cursor);
                return (null, null);
            }
        }

        public async Task<CursorTimeIdPageResponse<SpaceResponse>> GetSpaceByPageAsync(int pageSize, string? search, string? cursor = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
            {
                _logger.LogWarning("GetSpaceByPage pageSize无效: {PageSize}，使用默认值", pageSize);
                pageSize = DefaultPageSize;
            }
            var (createTime, id) = DecodeCursor(cursor);
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            _logger.LogInformation("GetSpaceByPage start: userId={UserId}, isAdmin={IsAdmin}, pageSize={PageSize}, search={Search}",
                currentUserId, currentIsAdmin, pageSize, search);

            List<Space> resultList;
            if (currentIsAdmin)
            {
                resultList = await _spaceRepository.GetSpaceListByLastIdAsync(pageSize, createTime, id, false, search: search, ct: ct);
            }
            else
            {
                resultList = await _spaceRepository.GetSpaceListByLastIdAsync(pageSize, createTime, id, false, currentUserId, search, ct);
            }

            var lastSpace = resultList.LastOrDefault();
            _logger.LogInformation("GetSpaceByPage success: count={Count}", resultList.Count);
            return new CursorTimeIdPageResponse<SpaceResponse>(
                resultList.Select(s => s.ToResponse(currentUserId, currentIsAdmin)), lastSpace?.CreatedAt, lastSpace?.Id);
        }

        public async Task<CursorTimeIdPageResponse<SpaceResponse>> GetTrashSpaceByPageAsync(int pageSize, string? search, string? cursor = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
            {
                _logger.LogWarning("GetTrashSpaceByPage pageSize无效: {PageSize}，使用默认值", pageSize);
                pageSize = DefaultPageSize;
            }
            var (createTime, id) = DecodeCursor(cursor);
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            _logger.LogInformation("GetTrashSpaceByPage start: userId={UserId}, isAdmin={IsAdmin}, pageSize={PageSize}, search={Search}",
                currentUserId, currentIsAdmin, pageSize, search);

            List<Space> resultList;
            if (currentIsAdmin)
            {
                resultList = await _spaceRepository.GetSpaceListByLastIdAsync(pageSize, createTime, id, search: search, ct: ct);
            }
            else
            {
                resultList = await _spaceRepository.GetSpaceListByLastIdAsync(pageSize, createTime, id, true, currentUserId, search, ct);
            }

            var lastUser = resultList.LastOrDefault();
            _logger.LogInformation("GetTrashSpaceByPage success: count={Count}", resultList.Count);
            return new CursorTimeIdPageResponse<SpaceResponse>(
                resultList.Select(s => s.ToResponse(currentUserId, currentIsAdmin)), lastUser?.CreatedAt, lastUser?.Id);
        }

        public async Task<SpaceResponse> GetSpaceDetailByIdAsync(Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            _logger.LogInformation("GetSpaceDetailById start: spaceId={SpaceId}, userId={UserId}, isAdmin={IsAdmin}",
                spaceId, currentUserId, currentIsAdmin);

            var space = await _spaceRepository.GetSpaceByIdAsync(spaceId, ct);
            if (space is null)
                throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

            _logger.LogInformation("GetSpaceDetailById success: spaceId={SpaceId}", spaceId);
            return space.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<SpaceResponse> CreateSpaceAsync(CreateSpaceModel createSpaceModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            _logger.LogInformation("CreateSpace start: userId={UserId}, name={Name}", currentUserId, createSpaceModel.Name);

            // AddSpaceAsync 内部在一个事务里插入 space 与 OWNER 成员，避免孤儿空间
            var space = await _spaceRepository.AddSpaceAsync(currentUserId, createSpaceModel, ct);
            if (space is null)
                throw new KnowException(HttpStatusCode.InternalServerError, "空间创建失败");

            _logger.LogInformation("CreateSpace success: spaceId={SpaceId}", space.Id);
            return space.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<SpaceResponse> ModifySpaceAsync(Guid spaceId, ModifySpaceModel modifySpaceModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            _logger.LogInformation("ModifySpace start: spaceId={SpaceId}, userId={UserId}", spaceId, currentUserId);

            var space = await _spaceRepository.ModifySpaceAsync(spaceId, modifySpaceModel, ct);
            if (space is null)
                throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

            _logger.LogInformation("ModifySpace success: spaceId={SpaceId}", spaceId);
            return space.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<SpaceResponse> DeleteSpaceAsync(Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            _logger.LogInformation("DeleteSpace start: spaceId={SpaceId}, userId={UserId}", spaceId, currentUserId);

            var space = await _spaceRepository.DeleteSpaceAsync(spaceId, ct);
            if (space is null)
                throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

            _logger.LogInformation("DeleteSpace success: spaceId={SpaceId}", spaceId);
            return space.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<SpaceResponse> RestoreSpaceAsync(Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            _logger.LogInformation("RestoreSpace start: spaceId={SpaceId}, userId={UserId}", spaceId, currentUserId);

            var space = await _spaceRepository.RestoreSpace(spaceId, ct);
            if (space is null)
                throw new KnowException(HttpStatusCode.NotFound, "空间不存在");

            _logger.LogInformation("RestoreSpace success: spaceId={SpaceId}", spaceId);
            return space.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<CursorTimeIdPageResponse<SpaceMemberResponse>> GetSpaceMemberByPageAsync(int pageSize, Guid spaceId, string? search, string? cursor = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
            {
                _logger.LogWarning("GetSpaceMemberByPageAsync pageSize无效: {PageSize}，使用默认值", pageSize);
                pageSize = DefaultPageSize;
            }
            var (createTime, id) = DecodeCursor(cursor);
            var currentUserId = _currentUser.Current().UserId;
            _logger.LogInformation("GetSpaceMemberByPageAsync start: spaceId={SpaceId}, userId={UserId}, pageSize={PageSize}, search={Search}",
                spaceId, currentUserId, pageSize, search);
            var resultList = await _spaceMemberRepository.GetSpaceMemberListByLastIdAsync(pageSize, spaceId, search ?? string.Empty, createTime, id, false, ct);
            var lastMember = resultList.LastOrDefault();
            _logger.LogInformation("GetSpaceMemberByPageAsync success: spaceId={SpaceId}, count={Count}", spaceId, resultList.Count);

            var targetIds = resultList.Select(m => m.UserId).Distinct().ToList();
            var spaceMemberNotes = targetIds.Count == 0
                ? new List<SpaceMemberNote>()
                : await _spaceMemberRepository.GetSpaceMemberNoteBySpaceAndUserIdAsync(spaceId, currentUserId, ct, targetIds);

            return new CursorTimeIdPageResponse<SpaceMemberResponse>(
                resultList.Select(s => s.ToResponse(spaceMemberNotes)), lastMember?.CreatedAt, lastMember?.Id);
        }

        public async Task<SpaceMemberResponse> CreateSpaceMemberAsync(Guid spaceId, CreateSpaceMemberModel createSpaceMemberModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            _logger.LogInformation("CreateSpaceMember start: spaceId={SpaceId}, targetUserId={TargetUserId}, operatorId={OperatorId}",
                spaceId, createSpaceMemberModel.UserId, currentUserId);

            var spaceMember = await _spaceMemberRepository.AddSpaceMemberAsync(spaceId, createSpaceMemberModel.UserId, UserRole.MEMBER, ct);
            var note = await _spaceMemberRepository.GetSpaceMemberNoteAsync(spaceId, currentUserId, spaceMember.UserId, ct);

            _logger.LogInformation("CreateSpaceMember success: spaceId={SpaceId}, memberId={MemberId}", spaceId, spaceMember.Id);
            return spaceMember.ToResponse(note);
        }

        public async Task<SpaceMemberResponse> ModifySpaceMemberNoteAsync(Guid spaceId, Guid memberId, ModifySpaceMemberNoteModel modifySpaceMemberNoteModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            _logger.LogInformation("ModifySpaceMemberNote start: spaceId={SpaceId}, memberId={MemberId}, operatorId={OperatorId}",
                spaceId, memberId, currentUserId);

            var spaceMember = await _spaceMemberRepository.ModifySpaceMemberNoteAsync(spaceId, memberId, currentUserId, modifySpaceMemberNoteModel.Note, ct);
            var note = await _spaceMemberRepository.GetSpaceMemberNoteAsync(spaceId, currentUserId, spaceMember.UserId, ct);

            _logger.LogInformation("ModifySpaceMemberNote success: spaceId={SpaceId}, memberId={MemberId}", spaceId, memberId);
            return spaceMember.ToResponse(note);
        }

        public async Task<SpaceMemberResponse> ModifySpaceMemberPermissionAsync(Guid spaceId, Guid memberId, ModifySpaceMemberPermissionModel modifySpaceMemberPermissionModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            if (modifySpaceMemberPermissionModel.CanManage is null)
                throw new KnowException(HttpStatusCode.BadRequest, "请指定是否可管理空间");

            _logger.LogInformation("ModifySpaceMemberPermission start: spaceId={SpaceId}, memberId={MemberId}, canManage={CanManage}, operatorId={OperatorId}",
                spaceId, memberId, modifySpaceMemberPermissionModel.CanManage.Value, currentUserId);

            var spaceMember = await _spaceMemberRepository.ModifySpaceMemberPermissionAsync(spaceId, memberId, modifySpaceMemberPermissionModel.CanManage.Value, ct);
            var note = await _spaceMemberRepository.GetSpaceMemberNoteAsync(spaceId, currentUserId, spaceMember.UserId, ct);

            _logger.LogInformation("ModifySpaceMemberPermission success: spaceId={SpaceId}, memberId={MemberId}", spaceId, memberId);
            return spaceMember.ToResponse(note);
        }

        public async Task<SpaceMemberResponse> DeleteSpaceMemberAsync(Guid spaceId, Guid memberId, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            _logger.LogInformation("DeleteSpaceMember start: spaceId={SpaceId}, memberId={MemberId}, operatorId={OperatorId}",
                spaceId, memberId, currentUserId);

            var spaceMember = await _spaceMemberRepository.DeleteSpaceMemberAsync(spaceId, memberId, ct);
            var note = await _spaceMemberRepository.GetSpaceMemberNoteAsync(spaceId, currentUserId, spaceMember.UserId, ct);

            _logger.LogInformation("DeleteSpaceMember success: spaceId={SpaceId}, memberId={MemberId}", spaceId, memberId);
            return spaceMember.ToResponse(note);
        }
    }
}
