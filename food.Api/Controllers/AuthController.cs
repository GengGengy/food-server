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
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthenticator authenticator, ILogger<AuthController> logger)
        {
            _authenticator = authenticator;
            _logger = logger;
        }

        [HttpPost("auth/send_register_verificationCode")]
        public async Task SendRegisterEmailAsync([FromBody] EmailModel email, CancellationToken ct)
        {
            _logger.LogInformation("HTTP POST /auth/send_register_verificationCode email={Email}", email.Email);
            await _authenticator.SendRegisterEmailAsync(email.Email, ct);
        }

        [HttpPost("auth/register")]
        public async Task Register([FromBody] RegisterModel registerModel, CancellationToken ct)
        {
            _logger.LogInformation("HTTP POST /auth/register email={Email}", registerModel.Email);
            await _authenticator.RegisterAsync(registerModel, ct);
        }

        [HttpPost("auth/login")]
        public async Task<UserTokenResponse> Login([FromBody] LoginModel loginModel, CancellationToken ct)
        {
            _logger.LogInformation("HTTP POST /auth/login email={Email}", loginModel.Email);
            return await _authenticator.LoginAsync(loginModel, ct);
        }

        [HttpPost("auth/refresh")]
        public async Task<UserTokenResponse> Refresh([FromBody] RefreshTokenModel refreshTokenModel, CancellationToken ct)
        {
            _logger.LogInformation("HTTP POST /auth/refresh");
            return await _authenticator.RefreshLoginAsync(refreshTokenModel, ct);
        }

        [Authorize]
        [HttpDelete("auth/logout")]
        public async Task Logout(CancellationToken ct)
        {
            _logger.LogInformation("HTTP DELETE /auth/logout");
            await _authenticator.LogoutAsync(ct);
        }
    }
}
