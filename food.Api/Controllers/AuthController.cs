using food.Application.Auth;
using food.Application.Contracts.Requests.UserAndAuth;
using food.Application.Contracts.Responses.UserAndAuth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace food.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthenticator _authenticator;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthenticator authenticator, ILogger<AuthController> logger)
        {
            _authenticator = authenticator;
            _logger = logger;
        }

        [HttpPost("send_register_verificationCode")]
        public async Task SendRegisterEmailAsync([FromBody] EmailModel email, CancellationToken ct)
            => await _authenticator.SendRegisterEmailAsync(email.Email, ct);

        [HttpPost("register")]
        public async Task RegisterAsync([FromBody] RegisterModel registerModel, CancellationToken ct)
            => await _authenticator.RegisterAsync(registerModel, ct);

        [HttpPost("login")]
        public async Task<UserTokenResponse> LoginAsync([FromBody] LoginModel loginModel, CancellationToken ct)
            => await _authenticator.LoginAsync(loginModel, ct);

        [HttpPost("refresh")]
        public async Task<UserTokenResponse> RefreshAsync([FromBody] RefreshTokenModel refreshTokenModel, CancellationToken ct)
            => await _authenticator.RefreshLoginAsync(refreshTokenModel, ct);

        [Authorize]
        [HttpDelete("logout")]
        public async Task LogoutAsync(CancellationToken ct)
            => await _authenticator.LogoutAsync(ct);
    }
}
