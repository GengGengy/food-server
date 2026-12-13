using food.Domain.Entities;
using food.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Auth
{
    public interface IAuthenticator
    {
        Task Register(RegisterModel registerModel, CancellationToken ct = default);
        Task<UserTokenModel> Login(LoginModel issueModel, CancellationToken ct = default);
        Task<UserTokenModel> RefreshLogin(RefreshTokenModel refreshTokenModel, CancellationToken ct = default);
        Task Logout(CancellationToken ct = default);
        Task SendRegisterEmailAsync(string email, CancellationToken ct = default);
        Task<User> GetCurrentUser();
        Task<User> ModifyCurrentUser(ModifyUserModel modifyUserModel);
    }
}
