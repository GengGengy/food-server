using food.Application.Auth;
using food.Domain.Entities;
using food.Domain.Exceptions;
using food.Domain.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using System.Net;

namespace food.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;
        private readonly IAuthenticator _authenticator;

        public AuthController(
            ILogger<AuthController> logger, IAuthenticator authenticator)
        {
            _logger = logger;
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
        public async Task<UserTokenModel> Login([FromBody] LoginModel loginModel)
            => await _authenticator.LoginAsync(loginModel);

        /// <summary>
        /// 刷新token
        /// </summary>
        /// <param name="refreshTokenModel"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost("refresh")]
        public async Task<UserTokenModel> Refresh([FromBody] RefreshTokenModel refreshTokenModel)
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
        public async Task<User> GetCurrentUserInfo()
            => await _authenticator.GetCurrentUserAsync();

        /// <summary>
        /// 部分修改用户数据
        /// </summary>
        /// <param name="modifyUserModel"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPatch("user")]
        public async Task<User> ModifyCurrentUser(ModifyUserModel modifyUserModel)
            => await _authenticator.ModifyCurrentUserAsync(modifyUserModel);
    }
}
