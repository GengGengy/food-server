using food.Application.Auth;
using food.Domain.Constants;
using food.Domain.Exceptions;
using food.Domain.Security;
using food.Infrastructure.Expand;
using food.Infrastructure.Helper;
using Microsoft.AspNetCore.Http;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Text;

namespace food.Infrastructure.Auth
{
    public sealed class Authenticator : IAuthenticator
    {
        private readonly IJwtIssuer _jwtIssuer;
        private readonly IDatabase _redis;
        private readonly IHttpContextAccessor _accessor;
        public Authenticator(IJwtIssuer jwtIssuer, IConnectionMultiplexer connectionMultiplexer, IHttpContextAccessor accessor)
        {
            _jwtIssuer = jwtIssuer;
            _redis = connectionMultiplexer.GetDatabase();
            _accessor = accessor;
        }

        public async Task<TokenModel> Login(IssueModel issueModel, CancellationToken ct = default)
        {
            //TODO 查库
            var userId = "123321";
            var email = "test@test.com";
            var displayName = "测试";
            var admin = false;

            return await _jwtIssuer.IssueAsync(userId, email, displayName, admin);
        }

        public async Task<TokenModel> RefreshLogin(RefreshTokenModel refreshTokenModel)
        {
            var jwtPayload = _accessor.Current();
            return await _jwtIssuer.RefreshAsync(jwtPayload.UserId, refreshTokenModel.RefreshToken, jwtPayload.SessionId);
        }

        public async Task Logout()
        {
            var jwtPayload = _accessor.Current();
            await _jwtIssuer.RevokeAsync(jwtPayload.UserId);
        }

        public async Task SendRegisterEmailAsync(string email, CancellationToken ct = default)
        {
            var expireMinutes = 10;
            var verificationCode = 6.RandomNumString();
            if (!await _redis.StringSetAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email), verificationCode, TimeSpan.FromMinutes(expireMinutes)))
                throw new KnowException(HttpStatusCode.InternalServerError, "存储验证码发生错误");
            var emailTitle = MailMessageTemplate.GetRegisterEmailTitle();
            var emailContent = MailMessageTemplate.GetRegisterEmailContent(verificationCode, expireMinutes);
            await MailHelper.SendByYeahAsync(email, emailTitle, emailContent);
        }
    }
}
