using food.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Auth
{
    public interface IAuthenticator
    {
        Task<TokenModel> Login(IssueModel issueModel, CancellationToken ct = default);

        Task SendRegisterEmailAsync(string email, CancellationToken ct = default);

        Task<TokenModel> RefreshLogin(RefreshTokenModel refreshTokenModel);

        Task Logout();
    }
}
