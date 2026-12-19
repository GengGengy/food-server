using food.Application.Contracts.Requests.Space;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.Space;
using food.Application.Contracts.Responses.UserAndAuth;
using food.Application.Expand;
using food.Application.Helper;
using food.Application.Infrastructure;
using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using food.Domain.Enum;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Spaces
{
    public class SpaceService : ISpaceService
    {
        private readonly ILogger<SpaceService> _logger;
        private readonly ISpaceRepository _spaceRepository;
        private readonly ICurrentUser _currentUser;

        public SpaceService(ILogger<SpaceService> logger, ISpaceRepository spaceRepository, ICurrentUser currentUser)
        {
            _logger = logger;
            _spaceRepository = spaceRepository;
            _currentUser = currentUser;
        }

        public async Task<CursorTimeIdPageResponse<SpaceResponse>> GetSpaceByPageAsync(int pageSize, string? search, string? cursor = null, CancellationToken ct = default)
        {
            var (createTime, id) = CursorCodecHelper.TimeIdDecode(cursor);
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            var resultList = new List<Space>();
            if (currentIsAdmin)
            {
                resultList = await _spaceRepository.GetSpaceListByLastIdAsync(pageSize, createTime, id, false, search: search);
            }
            else
            {
                resultList = await _spaceRepository.GetSpaceListByLastIdAsync(pageSize, createTime, id, false, true, currentUserId, search);
            }
            var lastUser = resultList.LastOrDefault();
            return new CursorTimeIdPageResponse<SpaceResponse>(resultList.Select(s => s.ToResponse(currentUserId, currentIsAdmin)), lastUser?.CreatedAt, lastUser?.Id);
        }

        public async Task<CursorTimeIdPageResponse<SpaceResponse>> GetTrashSpaceByPageAsync(int pageSize, string? search, string? cursor = null, CancellationToken ct = default)
        {
            var (createTime, id) = CursorCodecHelper.TimeIdDecode(cursor);
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            var resultList = new List<Space>();
            if (currentIsAdmin)
            {
                resultList = await _spaceRepository.GetSpaceListByLastIdAsync(pageSize, createTime, id, true, search: search);
            }
            else
            {
                resultList = await _spaceRepository.GetSpaceListByLastIdAsync(pageSize, createTime, id, true, true, currentUserId, search);
            }
            var lastUser = resultList.LastOrDefault();
            return new CursorTimeIdPageResponse<SpaceResponse>(resultList.Select(s => s.ToResponse(currentUserId, currentIsAdmin)), lastUser?.CreatedAt, lastUser?.Id);
        }

        public async Task<SpaceResponse> GetSpaceDetailByIdAsync(Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            var space = await _spaceRepository.GetSpaceByIdAsync(spaceId);
            return space.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<SpaceResponse> CreateSpaceAsync(CreateSpaceModel createSpaceModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            var space = await _spaceRepository.AddSpaceAsync(currentUserId, createSpaceModel);
            if (space.Id != default)
            {
                await _spaceRepository.AddSpaceMemberAsync(space.Id, currentUserId, UserRole.OWNER);
            }

            // 创建者成员写入后重新查询一次，返回包含 Creator / SpaceMembers 的完整最新数据
            var created = await _spaceRepository.GetSpaceByIdAsync(space.Id, ct);
            return created.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<SpaceResponse> ModifySpaceAsync(Guid spaceId, ModifySpaceModel modifySpaceModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            var space = await _spaceRepository.ModifySpaceAsync(spaceId, modifySpaceModel);
            return space.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<SpaceResponse> DeleteSpaceAsync(Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            var space = await _spaceRepository.DeleteSpaceAsync(spaceId);
            return space.ToResponse(currentUserId, currentIsAdmin);
        }

        public async Task<SpaceResponse> RestoreSpaceAsync(Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var currentIsAdmin = _currentUser.Current().IsAdmin;
            var space = await _spaceRepository.RestoreSpace(spaceId);
            return space.ToResponse(currentUserId, currentIsAdmin);
        }
    }
}
