using food.Api.Filters;
using food.Application.Contracts.Requests;
using food.Application.Contracts.Responses;
using food.Application.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace food.Api.Controllers
{
    [Route("api/users")]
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
        [HttpGet("me")]
        public async Task<UserResponse> GetCurrentUserInfo()
            => await _userService.GetCurrentUserAsync();

        /// <summary>
        /// 部分修改用户数据
        /// </summary>
        /// <param name="modifyUserModel"></param>
        /// <returns></returns>
        [HttpPatch("me")]
        public async Task<UserResponse> ModifyCurrentUser([FromBody] ModifyUserModel modifyUserModel)
            => await _userService.ModifyCurrentUserAsync(modifyUserModel);

        /// <summary>
        /// 管理员分页获取当前全部用户包含未删除
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="lastDataCreateDateTimeOffset"></param>
        /// <param name="lastDataId"></param>
        /// <returns></returns>
        [AdminAuthorize]
        [HttpGet("admin/all")]
        public async Task<CursorTimeIdPageResponse<UserResponse>> AdminGetAllUsersByPage([FromQuery] int pageSize, [FromQuery] string? cursor = null)
            => await _userService.AdminGetAllUsersByPage(pageSize, cursor);
    }
}
