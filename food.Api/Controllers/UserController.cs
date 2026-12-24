using food.Api.Filters;
using food.Application.Contracts.Requests.UserAndAuth;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.UserAndAuth;
using food.Application.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//TODO 缓存查询结果
namespace food.Api.Controllers
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly IUserService _userService;

        public UserController(ILogger<UserController> logger, IUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        [HttpGet("users/me")]
        public async Task<UserResponse> GetCurrentUserInfoAsync(CancellationToken ct)
            => await _userService.GetCurrentUserAsync(ct);

        [HttpPatch("users/me")]
        public async Task<UserResponse> ModifyCurrentUserAsync([FromBody] ModifyUserModel modifyUserModel, CancellationToken ct)
            => await _userService.ModifyCurrentUserAsync(modifyUserModel, ct);

        [HttpGet("users")]
        public async Task<CursorTimeIdPageResponse<UserDirectoryItemResponse>> GetAllUsersByPageAsync(
            [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] string? cursor = null, CancellationToken ct = default)
            => await _userService.GetUserDirectoryItemListByPageAsync(pageSize, search, cursor, ct);

        [AdminAuthorize]
        [HttpGet("admin/users")]
        public async Task<CursorTimeIdPageResponse<UserResponse>> AdminGetAllUsersByPageAsync(
            [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] string? cursor = null, CancellationToken ct = default)
            => await _userService.AdminGetAllUsersByPageAsync(pageSize, search, cursor, ct);

        [AdminAuthorize]
        [HttpPost("admin/users")]
        public async Task<UserResponse> AdminCreateUserAsync([FromBody] NoCheckEmailCreateUserModel userModel, CancellationToken ct)
            => await _userService.AdminCreateUserAsync(userModel, ct);

        [AdminAuthorize]
        [HttpPatch("admin/users/{id}")]
        public async Task<UserResponse> AdminUpdateUserAsync([FromRoute] Guid id, [FromBody] ModifyUserModel userModel, CancellationToken ct)
            => await _userService.AdminModifyUserAsync(id, userModel, ct);

        //TODO 删除用户时，要处理为空间创建人的情况，以及其他未考虑到的问题，空间成员也要同步软删除
        [AdminAuthorize]
        [HttpDelete("admin/users/{id}")]
        public async Task<UserResponse> AdminDeleteUserAsync([FromRoute] Guid id, CancellationToken ct)
            => await _userService.AdminDeleteUserAsync(id, ct);

        //TODO 恢复的时候要将其空间共享成员同步恢复
        [AdminAuthorize]
        [HttpPost("admin/users/{id}/restore")]
        public async Task<UserResponse> AdminRestoreUserAsync([FromRoute] Guid id, CancellationToken ct)
            => await _userService.AdminRestoreUserAsync(id, ct);
    }
}
