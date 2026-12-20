using food.Api.Filters;
using food.Application.Contracts.Requests.Space;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.Space;
using food.Application.Spaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace food.Api.Controllers
{
    //TODO 支持复制其他空间的菜品到新建的空间
    //TODO 要有预置的常用单位表，支持建空间自动复制到新建的空间
    [Route("api/spaces")]
    [ApiController]
    [Authorize]
    public class SpaceController : ControllerBase
    {
        private readonly ILogger<SpaceController> _logger;
        private readonly ISpaceService _spaceService;

        public SpaceController(ILogger<SpaceController> logger, ISpaceService spaceService)
        {
            _logger = logger;
            _spaceService = spaceService;
        }

        [HttpGet]
        public async Task<CursorTimeIdPageResponse<SpaceResponse>> GetSpaceByPageAsync(
            [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] string? cursor = null, CancellationToken ct = default)
        {
            _logger.LogInformation("HTTP GET /api/spaces pageSize={PageSize}, search={Search}", pageSize, search);
            return await _spaceService.GetSpaceByPageAsync(pageSize, search, cursor, ct);
        }

        [HttpGet("{spaceId}")]
        [SpaceAuthorize]
        public async Task<SpaceResponse> GetSpaceDetailByIdAsync([FromRoute] Guid spaceId, CancellationToken ct)
        {
            _logger.LogInformation("HTTP GET /api/spaces/{SpaceId}", spaceId);
            return await _spaceService.GetSpaceDetailByIdAsync(spaceId, ct);
        }

        [HttpGet("trash")]
        public async Task<CursorTimeIdPageResponse<SpaceResponse>> GetTrashSpaceByPageAsync(
            [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] string? cursor = null, CancellationToken ct = default)
        {
            _logger.LogInformation("HTTP GET /api/spaces/trash pageSize={PageSize}, search={Search}", pageSize, search);
            return await _spaceService.GetTrashSpaceByPageAsync(pageSize, search, cursor, ct);
        }

        [HttpPost]
        public async Task<SpaceResponse> CreateSpaceAsync([FromBody] CreateSpaceModel createSpaceModel, CancellationToken ct)
        {
            _logger.LogInformation("HTTP POST /api/spaces name={Name}", createSpaceModel.Name);
            return await _spaceService.CreateSpaceAsync(createSpaceModel, ct);
        }

        [HttpPatch("{spaceId}")]
        [SpaceManagerAuthorize]
        public async Task<SpaceResponse> ModifySpaceAsync([FromRoute] Guid spaceId, [FromBody] ModifySpaceModel modifySpaceModel, CancellationToken ct)
        {
            _logger.LogInformation("HTTP PATCH /api/spaces/{SpaceId}", spaceId);
            return await _spaceService.ModifySpaceAsync(spaceId, modifySpaceModel, ct);
        }

        [HttpDelete("{spaceId}")]
        [SpaceManagerAuthorize]
        public async Task<SpaceResponse> DeleteSpaceAsync([FromRoute] Guid spaceId, CancellationToken ct)
        {
            _logger.LogInformation("HTTP DELETE /api/spaces/{SpaceId}", spaceId);
            return await _spaceService.DeleteSpaceAsync(spaceId, ct);
        }

        [HttpPost("{spaceId}/restore")]
        [SpaceManagerAuthorize]
        public async Task<SpaceResponse> RestoreSpaceAsync([FromRoute] Guid spaceId, CancellationToken ct)
        {
            _logger.LogInformation("HTTP POST /api/spaces/{SpaceId}/restore", spaceId);
            return await _spaceService.RestoreSpaceAsync(spaceId, ct);
        }


        [HttpGet("{spaceId}/members")]
        [SpaceAuthorize]
        public async Task<CursorTimeIdPageResponse<SpaceMemberResponse>> GetSpaceMemberByPageAsync([FromQuery] int pageSize, [FromRoute] Guid spaceId,
            [FromQuery] string search, [FromQuery] string? cursor = null)
            => await _spaceService.GetSpaceMemberByPageAsync(pageSize, spaceId, search, cursor);

        [HttpPost("{spaceId}/members")]
        public async Task<SpaceMemberResponse> CreateSpaceMember([FromRoute] Guid spaceId, [FromBody] CreateSpaceMemberModel createSpaceMemberModel)
            => await _spaceService.CreateSpaceMemberAsync(spaceId, createSpaceMemberModel);

        [HttpPatch("{spaceId}/members/{spaceMemberId}")]
        public async Task<SpaceMemberResponse> ModifySpaceMember([FromRoute] Guid spaceId, [FromRoute] Guid spaceMemberId, [FromBody] ModifySpaceMemberModel modifySpaceMemberModel)
            => await _spaceService.ModifySpaceMemberAsync(spaceId, spaceMemberId, modifySpaceMemberModel);

        [HttpDelete("{spaceId}/members/{spaceMemberId}")]
        public async Task<SpaceMemberResponse> DeleteSpaceMember([FromRoute] Guid spaceId, [FromRoute] Guid spaceMemberId)
            => await _spaceService.DeleteSpaceMemberAsync(spaceId, spaceMemberId);
    }
}
