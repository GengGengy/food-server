using food.Application.Contracts.Requests.Space;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.Space;
using food.Application.Helper;
using food.Application.Infrastructure;
using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Spaces
{
    public interface ISpaceService
    {
        Task<CursorTimeIdPageResponse<SpaceResponse>> GetSpaceByPageAsync(int pageSize, string? search, string? cursor = null, CancellationToken ct = default);

        Task<CursorTimeIdPageResponse<SpaceResponse>> GetTrashSpaceByPageAsync(int pageSize, string? search, string? cursor = null, CancellationToken ct = default);

        Task<SpaceResponse> GetSpaceDetailByIdAsync(Guid spaceId, CancellationToken ct = default);

        Task<SpaceResponse> CreateSpaceAsync(CreateSpaceModel createSpaceModel, CancellationToken ct = default);

        Task<SpaceResponse> ModifySpaceAsync(Guid spaceId, ModifySpaceModel modifySpaceModel, CancellationToken ct = default);

        Task<SpaceResponse> DeleteSpaceAsync(Guid spaceId, CancellationToken ct = default);

        Task<SpaceResponse> RestoreSpaceAsync(Guid spaceId, CancellationToken ct = default);

        Task<CursorTimeIdPageResponse<SpaceMemberResponse>> GetSpaceMemberByPageAsync(int pageSize, Guid spaceId, string search, string? cursor = null, CancellationToken ct = default);

        Task<SpaceMemberResponse> CreateSpaceMemberAsync(Guid spaceId, CreateSpaceMemberModel createSpaceMemberModel, CancellationToken ct = default);

        Task<SpaceMemberResponse> ModifySpaceMemberAsync(Guid spaceId, Guid memberId, ModifySpaceMemberModel modifySpaceMemberModel, CancellationToken ct = default);

        Task<SpaceMemberResponse> DeleteSpaceMemberAsync(Guid spaceId, Guid memberId, CancellationToken ct = default);
    }
}
