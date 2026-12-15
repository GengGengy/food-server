using food.Domain.Entities;
using food.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Auth
{
    public interface IAuthenticator
    {
        Task RegisterAsync(RegisterModel registerModel, CancellationToken ct = default);
        Task<UserTokenModel> LoginAsync(LoginModel issueModel, CancellationToken ct = default);
        Task<UserTokenModel> RefreshLoginAsync(RefreshTokenModel refreshTokenModel, CancellationToken ct = default);
        Task LogoutAsync(CancellationToken ct = default);
        Task SendRegisterEmailAsync(string email, CancellationToken ct = default);
        Task<User> GetCurrentUserAsync();
        Task<User> ModifyCurrentUserAsync(ModifyUserModel modifyUserModel);
    }
}
