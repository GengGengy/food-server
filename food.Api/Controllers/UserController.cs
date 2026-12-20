using food.Api.Filters;
using food.Application.Contracts.Requests.UserAndAuth;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.UserAndAuth;
using food.Application.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<UserResponse> GetCurrentUserInfo(CancellationToken ct)
        {
            _logger.LogInformation("HTTP GET /api/users/me");
            return await _userService.GetCurrentUserAsync(ct);
        }

        [HttpPatch("users/me")]
        public async Task<UserResponse> ModifyCurrentUser([FromBody] ModifyUserModel modifyUserModel, CancellationToken ct)
        {
            _logger.LogInformation("HTTP PATCH /api/users/me");
            return await _userService.ModifyCurrentUserAsync(modifyUserModel, ct);
        }

        [HttpGet("users")]
        public async Task<CursorTimeIdPageResponse<UserDirectoryItemResponse>> GetAllUsersByPage(
            [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] string? cursor = null, CancellationToken ct = default)
        {
            _logger.LogInformation("HTTP GET /api/users pageSize={PageSize}, search={Search}", pageSize, search);
            return await _userService.GetUserDirectoryItemListByPageAsync(pageSize, search, cursor, ct);
        }

        [AdminAuthorize]
        [HttpGet("admin/users")]
        public async Task<CursorTimeIdPageResponse<UserResponse>> AdminGetAllUsersByPage(
            [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] string? cursor = null, CancellationToken ct = default)
        {
            _logger.LogInformation("HTTP GET /api/admin/users pageSize={PageSize}, search={Search}", pageSize, search);
            return await _userService.AdminGetAllUsersByPageAsync(pageSize, search, cursor, ct);
        }

        [AdminAuthorize]
        [HttpPost("admin/users")]
        public async Task<UserResponse> AdminCreateUser([FromBody] NoCheckEmailCreateUserModel userModel, CancellationToken ct)
        {
            _logger.LogInformation("HTTP POST /api/admin/users email={Email}", userModel.Email);
            return await _userService.AdminCreateUserAsync(userModel, ct);
        }

        [AdminAuthorize]
        [HttpPatch("admin/users/{id}")]
        public async Task<UserResponse> AdminUpdateUser([FromRoute] Guid id, [FromBody] ModifyUserModel userModel, CancellationToken ct)
        {
            _logger.LogInformation("HTTP PATCH /api/admin/users/{UserId}", id);
            return await _userService.AdminModifyUserAsync(id, userModel, ct);
        }

        [AdminAuthorize]
        [HttpDelete("admin/users/{id}")]
        public async Task<UserResponse> AdminDeleteUser([FromRoute] Guid id, CancellationToken ct)
        {
            _logger.LogInformation("HTTP DELETE /api/admin/users/{UserId}", id);
            return await _userService.AdminDeleteUserAsync(id, ct);
        }

        [AdminAuthorize]
        [HttpPost("admin/users/{id}/restore")]
        public async Task<UserResponse> AdminRestoreUser([FromRoute] Guid id, CancellationToken ct)
        {
            _logger.LogInformation("HTTP POST /api/admin/users/{UserId}/restore", id);
            return await _userService.AdminRestoreUserAsync(id, ct);
        }
    }
}
