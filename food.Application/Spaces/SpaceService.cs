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

        public SpaceService(ILogger<SpaceService> logger, ISpaceRepository spaceRepository, ICurrentUser currentUser)
        {
            _logger = logger;
            _spaceRepository = spaceRepository;
            _currentUser = currentUser;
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

        public async Task<CursorTimeIdPageResponse<SpaceMemberResponse>> GetSpaceMemberByPageAsync(int pageSize, Guid spaceId, string search, string? cursor = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
            {
                _logger.LogWarning("GetSpaceMemberByPageAsync pageSize无效: {PageSize}，使用默认值", pageSize);
                pageSize = DefaultPageSize;
            }
            var (createTime, id) = DecodeCursor(cursor);
            var currentUserId = _currentUser.Current().UserId;
            _logger.LogInformation("GetSpaceMemberByPageAsync start: userId={UserId}, pageSize={PageSize}, search={Search}",
                currentUserId, pageSize, search);
            var resultList = await _spaceRepository.GetSpaceMemberListByLastIdAsync(pageSize, spaceId, search, createTime, id, false, ct);
            var lastSpace = resultList.LastOrDefault();
            _logger.LogInformation("GetSpaceMemberByPageAsync success: count={Count}", resultList.Count);

            var spaceMemberNotes = await _spaceRepository.GetSpaceMemberNoteBySpaceAndUserIdAsync(spaceId, currentUserId);

            return new CursorTimeIdPageResponse<SpaceMemberResponse>(
                resultList.Select(s => s.ToResponse(spaceMemberNotes)), lastSpace?.CreatedAt, lastSpace?.Id);
        }

        public async Task<SpaceMemberResponse> CreateSpaceMemberAsync(Guid spaceId, CreateSpaceMemberModel createSpaceMemberModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var spaceMember = await _spaceRepository.AddSpaceMemberAsync(spaceId, createSpaceMemberModel.UserId, UserRole.MEMBER);
            var spaceMemberNotes = await _spaceRepository.GetSpaceMemberNoteBySpaceAndUserIdAsync(spaceId, currentUserId);
            return spaceMember.ToResponse(spaceMemberNotes);
        }

        public async Task<SpaceMemberResponse> ModifySpaceMemberAsync(Guid spaceId, Guid memberId, ModifySpaceMemberModel modifySpaceMemberModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var spaceMember = await _spaceRepository.ModifySpaceMemberAsync(currentUserId, memberId, modifySpaceMemberModel.Note, modifySpaceMemberModel.CanManage, ct);
            var spaceMemberNotes = await _spaceRepository.GetSpaceMemberNoteBySpaceAndUserIdAsync(spaceId, currentUserId);
            return spaceMember.ToResponse(spaceMemberNotes);
        }
    
        public async Task<SpaceMemberResponse> DeleteSpaceMemberAsync(Guid spaceId, Guid memberId, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var spaceMember = await _spaceRepository.DeleteSpaceMemberAsync(memberId, ct);
            var spaceMemberNotes = await _spaceRepository.GetSpaceMemberNoteBySpaceAndUserIdAsync(spaceId, currentUserId);
            return spaceMember.ToResponse(spaceMemberNotes);
        }
    }
}
