using food.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Auth
{
    public interface IAuthenticator
    {
        Task Register(RegisterModel registerModel);
        Task<TokenModel> Login(LoginModel issueModel, CancellationToken ct = default);
        Task<TokenModel> RefreshLogin(RefreshTokenModel refreshTokenModel);
        Task Logout();
        Task SendRegisterEmailAsync(string email, CancellationToken ct = default);
    }
}
