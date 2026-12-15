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
using System.Text.Json;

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

        public async Task RegisterAsync(RegisterModel registerModel, CancellationToken ct = default)
        {
            _logger.LogInformation($"Register-registerModel：{JsonSerializer.Serialize(registerModel)}");
            var existVerificationCode = await _redis.StringGetAsync(CacheKeyHelper.GetVerifyEmailCodeKey(registerModel.Email));
            _logger.LogInformation($"Register-existVerificationCode：{JsonSerializer.Serialize(existVerificationCode)}");

            if (existVerificationCode.IsNull || !registerModel.VerificationCode.Equals(existVerificationCode.ToString()))
                throw new KnowException(HttpStatusCode.ExpectationFailed, "请输入正确的验证码");
            var createUserId = await _userService.CreateUserAsync(registerModel.Email, registerModel.Password.ToHash_SHA256(), registerModel.DisplayName);
            _logger.LogInformation($"Register-createUserId：{createUserId}");

            if (createUserId == default)
            {
                throw new KnowException(HttpStatusCode.ExpectationFailed, "注册用户失败");
            }
            var deleteCodeResult = await _redis.KeyDeleteAsync(CacheKeyHelper.GetVerifyEmailCodeKey(registerModel.Email));
            _logger.LogInformation($"Register-deleteCodeResult：{JsonSerializer.Serialize(deleteCodeResult)}");
        }

        public async Task<UserTokenModel> LoginAsync(LoginModel loginModel, CancellationToken ct = default)
        {
            _logger.LogInformation($"Login-loginModel：{JsonSerializer.Serialize(loginModel)}");
            var user = await _userService.GetUserByEmail(loginModel.Email) ?? throw new KnowException(HttpStatusCode.ExpectationFailed, "该邮箱还未注册");
            if(!loginModel.Equals(user.PasswordHash))
                throw new KnowException(HttpStatusCode.ExpectationFailed, "输入的密码错误");

            var tokenModel = await _jwtIssuer.IssueAsync(user.Id, user.EmailLower, user.IsAdmin);
            _logger.LogInformation($"Login-tokenModel：{JsonSerializer.Serialize(tokenModel)}，user：{JsonSerializer.Serialize(user)}");

            return new UserTokenModel
            {
                AccessToken = tokenModel.AccessToken,
                RefreshToken = tokenModel.RefreshToken,
                User = user
            };
        }

        public async Task<UserTokenModel> RefreshLoginAsync(RefreshTokenModel refreshTokenModel, CancellationToken ct = default)
        {
            _logger.LogInformation($"RefreshLogin-refreshTokenModel：{JsonSerializer.Serialize(refreshTokenModel)}");

            var jwtPayload = _accessor.Current();
            var user = await _userService.GetUserById(jwtPayload.UserId);
            var tokenModel = await _jwtIssuer.RefreshAsync(jwtPayload.UserId, refreshTokenModel.RefreshToken, jwtPayload.SessionId);

            _logger.LogInformation($"RefreshLogin-jwtPayload：{JsonSerializer.Serialize(jwtPayload)}，" +
                $"user：{JsonSerializer.Serialize(user)}，tokenModel：{JsonSerializer.Serialize(tokenModel)}");

            return new UserTokenModel
            {
                AccessToken = tokenModel.AccessToken,
                RefreshToken = tokenModel.RefreshToken,
                User = user
            };
        }

        public async Task LogoutAsync(CancellationToken ct = default)
        {
            var jwtPayload = _accessor.Current();
            _logger.LogInformation($"Logout-jwtPayload：{JsonSerializer.Serialize(jwtPayload)}");
            await _jwtIssuer.RevokeAsync(jwtPayload.UserId);
        }

        public async Task SendRegisterEmailAsync(string email, CancellationToken ct = default)
        {
            int.TryParse(_configuration["MailSettings:VerifyEmailCodeExpireMinutes"]!, out var expireMinutes);
            int.TryParse(_configuration["MailSettings:GetLimitMin"]!, out var getLimitMin);
            _logger.LogInformation($"SendRegisterEmailAsync-expireMinutes：{expireMinutes}，getLimitMin：{getLimitMin}");

            if (!0.Equals(getLimitMin))
            {
                var historyVerificationCodeExpirTimespan = await _redis.KeyTimeToLiveAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email));
                _logger.LogInformation($"SendRegisterEmailAsync-historyVerificationCodeExpirTimespan：{JsonSerializer.Serialize(historyVerificationCodeExpirTimespan)}");

                if (historyVerificationCodeExpirTimespan.HasValue)
                {
                    var historyVerificationCodeExpirMin = historyVerificationCodeExpirTimespan.Value.TotalMinutes;
                    if (expireMinutes - historyVerificationCodeExpirMin < getLimitMin)
                        throw new KnowException(HttpStatusCode.ExpectationFailed, $"当前邮箱获取验证码过于频繁，请{getLimitMin}分钟后再次尝试");
                }
            }

            var existTheEmailUser = await _userService.GetUserByEmail(email);
            _logger.LogInformation($"SendRegisterEmailAsync-existTheEmailUser：{JsonSerializer.Serialize(existTheEmailUser)}");

            if (existTheEmailUser is not null)
                throw new KnowException(HttpStatusCode.ExpectationFailed, "当前邮箱已经被注册，请返回登录或更换邮箱");
            var verificationCode = 6.RandomNumString();
            if (!await _redis.StringSetAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email), verificationCode, TimeSpan.FromMinutes(expireMinutes)))
                throw new KnowException(HttpStatusCode.InternalServerError, "存储验证码发生错误");
            var emailTitle = MailMessageTemplate.GetRegisterEmailTitle();
            var emailContent = MailMessageTemplate.GetRegisterEmailContent(verificationCode, expireMinutes);
            _logger.LogInformation($"SendRegisterEmailAsync-emailTitle：{emailTitle}，emailContent：{emailContent}");

            await MailHelper.SendByYeahAsync(email, emailTitle, emailContent);
        }

        public async Task<User> GetCurrentUserAsync()
        {
            var jwtPayload = _accessor.Current();
            var user = await _userService.GetUserById(jwtPayload.UserId);
            _logger.LogInformation($"GetCurrentUser-jwtPayload：{JsonSerializer.Serialize(jwtPayload)}，user：{JsonSerializer.Serialize(user)}");

            return user;
        }

        public async Task<User> ModifyCurrentUserAsync(ModifyUserModel modifyUserModel)
        {
            _logger.LogInformation($"ModifyCurrentUser-modifyUserModel：{JsonSerializer.Serialize(modifyUserModel)}");

            var jwtPayload = _accessor.Current();
            var user = await _userService.ModifyUserAsync(jwtPayload.UserId, modifyUserModel);
            _logger.LogInformation($"ModifyCurrentUser-jwtPayload：{JsonSerializer.Serialize(jwtPayload)}，user：{JsonSerializer.Serialize(user)}");

            return user;
        }
    }
}
