using food.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Auth
{
    public interface IJwtIssuer
    {
        /// <summary>
        /// 签发accessToken
        /// </summary>
        /// <param name="jwtPayload"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<TokenModel> IssueAsync(IssueModel loginModel, CancellationToken ct = default);

        /// <summary>
        /// 使用refreshToken刷新accessToken
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<TokenModel> RefreshAsync(string refreshToken, CancellationToken ct = default);

        /// <summary>
        /// 撤销refreshToken
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task RevokeAsync(string refreshToken, CancellationToken ct = default);
    }
}
