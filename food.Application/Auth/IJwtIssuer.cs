using food.Domain.Security;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace food.Application.Auth
{
    public interface IJwtIssuer
    {
        /// <summary>
        /// 签发accessToken
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="email"></param>
        /// <param name="displayName"></param>
        /// <param name="isAdmin"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<TokenModel> IssueAsync(string userId, string email, string displayName, bool isAdmin, CancellationToken ct = default);

        /// <summary>
        /// 使用refreshToken刷新accessToken
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="refreshToken"></param>
        /// <param name="sessionId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<TokenModel> RefreshAsync(string userId, string refreshToken, Guid sessionId, CancellationToken ct = default);

        /// <summary>
        /// 撤销refreshToken
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task RevokeAsync(string userId, CancellationToken ct = default);

        /// <summary>
        /// 验证token是否废弃
        /// </summary>
        /// <param name="claimsPrincipal"></param>
        /// <returns></returns>
        Task CheckTokenAbandon(ClaimsPrincipal claimsPrincipal);
    }
}
