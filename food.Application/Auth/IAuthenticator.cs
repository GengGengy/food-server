using food.Application.Contracts.Requests;
using food.Application.Contracts.Responses;

namespace food.Application.Auth
{
    public interface IAuthenticator
    {
        Task RegisterAsync(RegisterModel registerModel, CancellationToken ct = default);
        Task<UserTokenResponse> LoginAsync(LoginModel issueModel, CancellationToken ct = default);
        Task<UserTokenResponse> RefreshLoginAsync(RefreshTokenModel refreshTokenModel, CancellationToken ct = default);
        Task LogoutAsync(CancellationToken ct = default);
        Task SendRegisterEmailAsync(string email, CancellationToken ct = default);
        Task<UserResponse> GetCurrentUserAsync();
        Task<UserResponse> ModifyCurrentUserAsync(ModifyUserModel modifyUserModel);
    }
}
