using food.Api.Filters;
using food.Application.Contracts.Requests.UserAndAuth;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.UserAndAuth;
using food.Application.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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

        /// <summary>
        /// 获取当前登录用户信息
        /// </summary>
        /// <returns></returns>
        [HttpGet("users/me")]
        public async Task<UserResponse> GetCurrentUserInfo()
            => await _userService.GetCurrentUserAsync();

        /// <summary>
        /// 部分修改用户数据
        /// </summary>
        /// <param name="modifyUserModel"></param>
        /// <returns></returns>
        [HttpPatch("users/me")]
        public async Task<UserResponse> ModifyCurrentUser([FromBody] ModifyUserModel modifyUserModel)
            => await _userService.ModifyCurrentUserAsync(modifyUserModel);

        /// <summary>
        /// 分页获取当前全部用户不包含删除
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="lastDataCreateDateTimeOffset"></param>
        /// <param name="lastDataId"></param>
        /// <returns></returns>
        [HttpGet("users")]
        public async Task<CursorTimeIdPageResponse<UserDirectoryItemResponse>> GetAllUsersByPage([FromQuery] int pageSize, [FromQuery] string? search = null, [FromQuery] string? cursor = null)
            => await _userService.GetUserDirectoryItemListByPageAsync(pageSize, search, cursor);

        /// <summary>
        /// 管理员分页获取当前全部用户包含删除
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="lastDataCreateDateTimeOffset"></param>
        /// <param name="lastDataId"></param>
        /// <returns></returns>
        [AdminAuthorize]
        [HttpGet("admin/users")]
        public async Task<CursorTimeIdPageResponse<UserResponse>> AdminGetAllUsersByPage([FromQuery] int pageSize, [FromQuery] string? search = null, [FromQuery] string? cursor = null)
            => await _userService.AdminGetAllUsersByPageAsync(pageSize, search, cursor);

        /// <summary>
        /// 管理员创建用户
        /// </summary>
        /// <param name="userModel"></param>
        /// <returns></returns>
        [AdminAuthorize]
        [HttpPost("admin/users")]
        public async Task<UserResponse> AdminCreateUser([FromBody] NoCheckEmailCreateUserModel userModel)
            => await _userService.AdminCreateUserAsync(userModel);

        /// <summary>
        /// 管理员修改用户
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userModel"></param>
        /// <returns></returns>
        [AdminAuthorize]
        [HttpPatch("admin/users/{id}")]
        public async Task<UserResponse> AdminUpdateUser([FromRoute] Guid id, [FromBody] ModifyUserModel userModel)
            => await _userService.AdminModifyUserAsync(id, userModel);

        /// <summary>
        /// 管理员删除用户
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AdminAuthorize]
        [HttpDelete("admin/users/{id}")]
        public async Task<UserResponse> AdminDeleteUser([FromRoute] Guid id)
            => await _userService.AdminDeleteUserAsync(id);
    }
}
