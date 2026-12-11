using food.Application.Auth;
using food.Domain.Constants;
using food.Domain.Exceptions;
using food.Domain.Security;
using food.Infrastructure.Expand;
using food.Infrastructure.Helper;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace food.Infrastructure.Auth
{
    public sealed class Authenticator : IAuthenticator
    {
        private readonly IJwtIssuer _jwtIssuer;
        private readonly IDatabase _redis;

        public Authenticator(IJwtIssuer jwtIssuer, IConnectionMultiplexer connectionMultiplexer)
        {
            _jwtIssuer = jwtIssuer;
            _redis = connectionMultiplexer.GetDatabase();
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
