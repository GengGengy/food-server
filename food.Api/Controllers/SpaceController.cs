using food.Api.Filters;
using food.Application.Contracts.Requests.Space;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.Space;
using food.Application.Spaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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

        /// <summary>
        /// 根据权限分页获取未删除空间
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="search"></param>
        /// <param name="cursor"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<CursorTimeIdPageResponse<SpaceResponse>> GetSpaceByPageAsync([FromQuery] int pageSize, [FromQuery] string? search, [FromQuery] string? cursor)
            => await _spaceService.GetSpaceByPageAsync(pageSize, search, cursor);

        /// <summary>
        /// 根据空间Id获取空间详情
        /// </summary>
        /// <param name="spaceId"></param>
        /// <returns></returns>
        [HttpGet("{spaceId}")]
        [SpaceAuthorize]
        public async Task<SpaceDetailResponse> GetSpaceDetailByIdAsync([FromQuery] Guid spaceId)
            => await _spaceService.GetSpaceDetailByIdAsync(spaceId);

        /// <summary>
        /// 根据权限分页获取删除空间
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="search"></param>
        /// <param name="cursor"></param>
        /// <returns></returns>
        [HttpGet("/trash")]
        public async Task<CursorTimeIdPageResponse<SpaceResponse>> GetTrashSpaceByPageAsync([FromQuery] int pageSize, [FromQuery] string? search, [FromQuery] string? cursor)
            => await _spaceService.GetTrashSpaceByPageAsync(pageSize, search, cursor);

        /// <summary>
        /// 创建空间
        /// </summary>
        /// <param name="createSpaceModel"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<SpaceResponse> CreateSpaceAsync([FromBody] CreateSpaceModel createSpaceModel)
            => await _spaceService.CreateSpaceAsync(createSpaceModel);

        /// <summary>
        /// 修改空间
        /// </summary>
        /// <param name="spaceId"></param>
        /// <param name="modifySpaceModel"></param>
        /// <returns></returns>
        [HttpPatch("{spaceId}")]
        [SpaceManagerAuthorize]
        public async Task<SpaceResponse> ModifySpaceAsync([FromRoute] Guid spaceId, [FromBody] ModifySpaceModel modifySpaceModel)
            => await _spaceService.ModifySpaceAsync(spaceId, modifySpaceModel);

        /// <summary>
        /// 删除空间
        /// </summary>
        /// <param name="spaceId"></param>
        /// <returns></returns>
        [HttpDelete("{spaceId}")]
        [SpaceManagerAuthorize]
        public async Task<SpaceResponse> DeleteSpaceAsync([FromRoute] Guid spaceId)
            => await _spaceService.DeleteSpaceAsync(spaceId);

        /// <summary>
        /// 恢复空间
        /// </summary>
        /// <param name="spaceId"></param>
        /// <returns></returns>
        [HttpPost("/{spaceId}/restore")]
        [SpaceManagerAuthorize]
        public async Task<SpaceResponse> RestoreSpaceAsync([FromRoute] Guid spaceId)
            => await _spaceService.RestoreSpaceAsync(spaceId);
    }
}
