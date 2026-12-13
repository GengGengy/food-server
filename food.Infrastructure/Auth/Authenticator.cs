using food.Application.Auth;
using food.Domain.Constants;
using food.Domain.Entities;
using food.Domain.Exceptions;
using food.Domain.Security;
using food.Infrastructure.Database;
using food.Infrastructure.Database.Service;
using food.Infrastructure.Expand;
using food.Infrastructure.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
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
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<Authenticator> _logger;
        public Authenticator(IJwtIssuer jwtIssuer, IConnectionMultiplexer connectionMultiplexer, IHttpContextAccessor accessor, IUserService userService, IConfiguration configuration, ILogger<Authenticator> logger)
        {
            _jwtIssuer = jwtIssuer;
            _redis = connectionMultiplexer.GetDatabase();
            _accessor = accessor;
            _userService = userService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task Register(RegisterModel registerModel, CancellationToken ct = default)
        {
            var existVerificationCode = await _redis.StringGetAsync(CacheKeyHelper.GetVerifyEmailCodeKey(registerModel.Email));
            if (existVerificationCode.IsNull || !registerModel.VerificationCode.Equals(existVerificationCode.ToString()))
                throw new KnowException(HttpStatusCode.ExpectationFailed, "请输入正确的验证码");
            var createUserId = await _userService.CreateUserAsync(registerModel.Email, registerModel.Password.ToHash_SHA256(), registerModel.DisplayName);
            if(createUserId == default)
            {
                throw new KnowException(HttpStatusCode.ExpectationFailed, "注册用户失败");
            }
            await _redis.KeyDeleteAsync(CacheKeyHelper.GetVerifyEmailCodeKey(registerModel.Email));
        }

        public async Task<UserTokenModel> Login(LoginModel loginModel, CancellationToken ct = default)
        {
            var user = await _userService.GetUserByEmail(loginModel.Email) ?? throw new KnowException(HttpStatusCode.ExpectationFailed, "该邮箱还未注册");
            if(!loginModel.Equals(user.PasswordHash))
                throw new KnowException(HttpStatusCode.ExpectationFailed, "输入的密码错误");

            var tokenModel = await _jwtIssuer.IssueAsync(user.Id, user.EmailLower, user.IsAdmin);
            return new UserTokenModel
            {
                AccessToken = tokenModel.AccessToken,
                RefreshToken = tokenModel.RefreshToken,
                User = user
            };
        }

        public async Task<UserTokenModel> RefreshLogin(RefreshTokenModel refreshTokenModel, CancellationToken ct = default)
        {
            var jwtPayload = _accessor.Current();
            var user = await _userService.GetUserById(jwtPayload.UserId);
            var tokenModel = await _jwtIssuer.RefreshAsync(jwtPayload.UserId, refreshTokenModel.RefreshToken, jwtPayload.SessionId);
            return new UserTokenModel
            {
                AccessToken = tokenModel.AccessToken,
                RefreshToken = tokenModel.RefreshToken,
                User = user
            };
        }

        public async Task Logout(CancellationToken ct = default)
        {
            
            var jwtPayload = _accessor.Current();
            await _jwtIssuer.RevokeAsync(jwtPayload.UserId);
        }

        public async Task SendRegisterEmailAsync(string email, CancellationToken ct = default)
        {
            int.TryParse(_configuration["MailSettings:VerifyEmailCodeExpireMinutes"]!, out var expireMinutes);
            int.TryParse(_configuration["MailSettings:GetLimitMin"]!, out var getLimitMin);
            if (!0.Equals(getLimitMin))
            {
                var historyVerificationCodeExpirTimespan = await _redis.KeyTimeToLiveAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email));
                if (historyVerificationCodeExpirTimespan.HasValue)
                {
                    var historyVerificationCodeExpirMin = historyVerificationCodeExpirTimespan.Value.TotalMinutes;
                    if (expireMinutes - historyVerificationCodeExpirMin < getLimitMin)
                        throw new KnowException(HttpStatusCode.ExpectationFailed, $"当前邮箱获取验证码过于频繁，请{getLimitMin}分钟后再次尝试");
                }
            }

            var existTheEmailUser = await _userService.GetUserByEmail(email);
            if (existTheEmailUser is not null)
                throw new KnowException(HttpStatusCode.ExpectationFailed, "当前邮箱已经被注册，请返回登录或更换邮箱");
            var verificationCode = 6.RandomNumString();
            if (!await _redis.StringSetAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email), verificationCode, TimeSpan.FromMinutes(expireMinutes)))
                throw new KnowException(HttpStatusCode.InternalServerError, "存储验证码发生错误");
            var emailTitle = MailMessageTemplate.GetRegisterEmailTitle();
            var emailContent = MailMessageTemplate.GetRegisterEmailContent(verificationCode, expireMinutes);
            await MailHelper.SendByYeahAsync(email, emailTitle, emailContent);
        }

        public async Task<User> GetCurrentUser()
        {
            var jwtPayload = _accessor.Current();
            var user = await _userService.GetUserById(jwtPayload.UserId);
            return user;
        }

        public async Task<User> ModifyCurrentUser(ModifyUserModel modifyUserModel)
        {
            var jwtPayload = _accessor.Current();
            var user = await _userService.ModifyUserAsync(jwtPayload.UserId, modifyUserModel);
            return user;
        }
    }
}
