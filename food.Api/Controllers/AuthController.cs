using food.Application.Auth;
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
        /// 注册
        /// </summary>
        /// <param name="registerModel"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task Register([FromBody] RegisterModel registerModel)
            => await _authenticator.Register(registerModel);

        /// <summary>
        /// 签发token
        /// </summary>
        /// <param name="issueModel"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public async Task<TokenModel> Login([FromBody] LoginModel loginModel)
            => await _authenticator.Login(loginModel);

        /// <summary>
        /// 刷新token
        /// </summary>
        /// <param name="refreshTokenModel"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost("refresh")]
        public async Task<TokenModel> Refresh([FromBody] RefreshTokenModel refreshTokenModel)
            => await _authenticator.RefreshLogin(refreshTokenModel);

        /// <summary>
        /// 登出
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpDelete("logout")]
        public async Task Logout()
            => await _authenticator.Logout();
    }
}
