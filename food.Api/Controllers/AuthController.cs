using food.Application.Auth;
using food.Application.Contracts.Requests;
using food.Application.Contracts.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace food.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthenticator _authenticator;

        public AuthController(IAuthenticator authenticator)
        {
            _authenticator = authenticator;
        }

        /// <summary>
        /// 获取注册邮箱验证码
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        [HttpPost("send_register_verificationCode")]
        public async Task SendRegisterEmailAsync([FromBody] EmailModel email)
            => await _authenticator.SendRegisterEmailAsync(email.Email);

        /// <summary>
        /// 注册
        /// </summary>
        /// <param name="registerModel"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task Register([FromBody] RegisterModel registerModel)
            => await _authenticator.RegisterAsync(registerModel);

        /// <summary>
        /// 登录-签发Token
        /// </summary>
        /// <param name="issueModel"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public async Task<UserTokenResponse> Login([FromBody] LoginModel loginModel)
            => await _authenticator.LoginAsync(loginModel);

        /// <summary>
        /// 刷新token
        /// </summary>
        /// <param name="refreshTokenModel"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost("refresh")]
        public async Task<UserTokenResponse> Refresh([FromBody] RefreshTokenModel refreshTokenModel)
            => await _authenticator.RefreshLoginAsync(refreshTokenModel);

        /// <summary>
        /// 登出
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpDelete("logout")]
        public async Task Logout()
            => await _authenticator.LogoutAsync();

        /// <summary>
        /// 获取当前登录用户信息
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("user")]
        public async Task<UserResponse> GetCurrentUserInfo()
            => await _authenticator.GetCurrentUserAsync();

        /// <summary>
        /// 部分修改用户数据
        /// </summary>
        /// <param name="modifyUserModel"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPatch("user")]
        public async Task<UserResponse> ModifyCurrentUser(ModifyUserModel modifyUserModel)
            => await _authenticator.ModifyCurrentUserAsync(modifyUserModel);
    }
}
