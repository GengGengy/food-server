using food.Application.Auth;
using food.Application.Contracts.Requests.UserAndAuth;
using food.Application.Contracts.Responses.UserAndAuth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace food.Api.Controllers
{
    [Route("api")]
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
        [HttpPost("auth/send_register_verificationCode")]
        public async Task SendRegisterEmailAsync([FromBody] EmailModel email)
            => await _authenticator.SendRegisterEmailAsync(email.Email);

        /// <summary>
        /// 注册
        /// </summary>
        /// <param name="registerModel"></param>
        /// <returns></returns>
        [HttpPost("auth/register")]
        public async Task Register([FromBody] RegisterModel registerModel)
            => await _authenticator.RegisterAsync(registerModel);

        /// <summary>
        /// 登录-签发Token
        /// </summary>
        /// <param name="issueModel"></param>
        /// <returns></returns>
        [HttpPost("auth/login")]
        public async Task<UserTokenResponse> Login([FromBody] LoginModel loginModel)
            => await _authenticator.LoginAsync(loginModel);

        /// <summary>
        /// 刷新token
        /// </summary>
        /// <param name="refreshTokenModel"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost("auth/refresh")]
        public async Task<UserTokenResponse> Refresh([FromBody] RefreshTokenModel refreshTokenModel)
            => await _authenticator.RefreshLoginAsync(refreshTokenModel);

        /// <summary>
        /// 登出
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpDelete("auth/logout")]
        public async Task Logout()
            => await _authenticator.LogoutAsync();
    }
}
