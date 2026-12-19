using food.Application.Contracts.Requests.UserAndAuth;
using food.Application.Contracts.Responses.UserAndAuth;

namespace food.Application.Auth
{
    public interface IAuthenticator
    {
        Task RegisterAsync(RegisterModel registerModel, CancellationToken ct = default);
        Task<UserTokenResponse> LoginAsync(LoginModel issueModel, CancellationToken ct = default);
        Task<UserTokenResponse> RefreshLoginAsync(RefreshTokenModel refreshTokenModel, CancellationToken ct = default);
        Task LogoutAsync(CancellationToken ct = default);
        Task SendRegisterEmailAsync(string email, CancellationToken ct = default);
    }
}
