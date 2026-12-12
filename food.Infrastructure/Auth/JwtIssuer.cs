using food.Application.Auth;
using food.Domain.Exceptions;
using food.Domain.Security;
using food.Infrastructure.Expand;
using food.Infrastructure.Helper;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace food.Infrastructure.Auth
{
    public sealed class JwtIssuer : IJwtIssuer
    {
        private readonly IConfiguration _configuration;
        private static readonly JsonWebTokenHandler Handler = new JsonWebTokenHandler();
        private readonly IDatabase _redis;
        private readonly IMemoryCache _memoryCache;

        private const string SetWithGetScript = @"
local old = redis.call('GET', KEYS[1])
redis.call('SET', KEYS[1], ARGV[1], 'PX', ARGV[2])
return old";

        private const string KeepTtlSetScript = @"
local ttl = redis.call('PTTL', KEYS[1])
if ttl == -2 then
    return 0
elseif ttl == -1 then
    redis.call('SET', KEYS[1], ARGV[1])
    return 1
else
    redis.call('SET', KEYS[1], ARGV[1], 'PX', ttl)
    return 1
end
";

        public JwtIssuer(IConfiguration configuration, IConnectionMultiplexer connectionMultiplexer, IMemoryCache memoryCache)
        {
            _configuration = configuration;
            _redis = connectionMultiplexer.GetDatabase();
            _memoryCache = memoryCache;
        }

        //TODO 完善，异常处理
        public async Task<TokenModel> IssueAsync(string userId, string email, string displayName, bool isAdmin, CancellationToken ct = default)
        {
            var sessionId = Guid.NewGuid();
            var jwtId = Guid.NewGuid();
            var jwtPayload = new JWTPayload(userId, email, displayName, isAdmin, sessionId, jwtId);

            var accessToken = await GetAccessTokenAsync(jwtPayload, ct);
            var refreshToken = await GetRefreshTokenAsync(ct);

            int.TryParse(_configuration["JwtSettings:RefreshExpireHour"]!, out var refreshExpireHour);
            var refreshPayload = new RefreshPayload(userId, email, displayName, isAdmin, sessionId, refreshToken.ToHash_SHA256());

            //查到旧值再写回redis给session做黑名单
            var oldResult = await _redis.ScriptEvaluateAsync(
                SetWithGetScript,
                new RedisKey[] { CacheKeyHelper.GetRefreshTokenKey(userId) },
                new RedisValue[] { JsonSerializer.Serialize(refreshPayload), TimeSpan.FromHours(refreshExpireHour).TotalMilliseconds});

            if (!oldResult.IsNull)
            {
                var oldRefreshPayload = JsonSerializer.Deserialize<RefreshPayload>(oldResult.ToString());
                var oldSessionId = oldRefreshPayload.SessionId;
                await _redis.StringSetAsync(CacheKeyHelper.GetAbandonSessionKey(oldSessionId), sessionId.ToString(), TimeSpan.FromHours(refreshExpireHour));
            }

            return new TokenModel
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        public async Task<TokenModel> RefreshAsync(string userId, string refreshToken, Guid sessionId, CancellationToken ct = default)
        {
            var refreshPayloadResult = await _redis.StringGetAsync(CacheKeyHelper.GetRefreshTokenKey(userId));
            if (refreshPayloadResult.IsNull)
                throw new KnowException(HttpStatusCode.Unauthorized, "无效的RefreshToken：不存在已有的登录信息");
            var refreshPayload = JsonSerializer.Deserialize<RefreshPayload>(refreshPayloadResult.ToString());
            if(!sessionId.Equals(refreshPayload.SessionId) || !refreshToken.ToHash_SHA256().Equals(refreshPayload.RefreshTokenHashSHA256))
                throw new KnowException(HttpStatusCode.Unauthorized, "无效的RefreshToken：当前SessionId或RefreshToken已过期或是无效的");
            var jwtId = Guid.NewGuid();
            var jwtPayload = new JWTPayload(refreshPayload.UserId, refreshPayload.Email, refreshPayload.DisplayName, refreshPayload.IsAdmin, refreshPayload.SessionId, jwtId);
            var newAccessToken = await GetAccessTokenAsync(jwtPayload, ct);
            var newRefreshToken = await GetRefreshTokenAsync(ct);
            refreshPayload.RefreshTokenHashSHA256 = newRefreshToken.ToHash_SHA256();
            await _redis.ScriptEvaluateAsync(
                KeepTtlSetScript,
                new RedisKey[] { CacheKeyHelper.GetRefreshTokenKey(userId) },
                new RedisValue[] { JsonSerializer.Serialize(refreshPayload) });
            return new TokenModel
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }

        public async Task RevokeAsync(string userId, CancellationToken ct = default)
        {
            int.TryParse(_configuration["JwtSettings:RefreshExpireHour"]!, out var refreshExpireHour);
            var oldResult = await _redis.StringGetAsync(CacheKeyHelper.GetRefreshTokenKey(userId));
            if (!oldResult.IsNull)
            {
                var oldRefreshPayload = JsonSerializer.Deserialize<RefreshPayload>(oldResult.ToString());
                var oldSessionId = oldRefreshPayload.SessionId;
                await _redis.KeyDeleteAsync(CacheKeyHelper.GetRefreshTokenKey(userId));
                await _redis.StringSetAsync(CacheKeyHelper.GetAbandonSessionKey(oldSessionId), oldSessionId.ToString(), TimeSpan.FromHours(refreshExpireHour));
            }
        }

        public async Task CheckTokenAbandon(ClaimsPrincipal claimsPrincipal)
        {
            var jwtPayload = claimsPrincipal.ToJWTPayload();
            var abandonSessionCacheKey = CacheKeyHelper.GetAbandonSessionKey(jwtPayload.SessionId);
            if (!_memoryCache.TryGetValue<string>(abandonSessionCacheKey, out var nextSessionId))
            {
                var abandonSessionResult = await _redis.StringGetAsync(abandonSessionCacheKey);
                if (!abandonSessionResult.IsNull)
                {
                    nextSessionId = abandonSessionResult.ToString();
                    var ttl = await _redis.KeyTimeToLiveAsync(abandonSessionCacheKey);
                    if(ttl.HasValue)
                        _memoryCache.Set(abandonSessionCacheKey, nextSessionId, TimeSpan.FromTicks(ttl.Value.Ticks / 2));
                }
            }

            if(!string.IsNullOrEmpty(nextSessionId))
                throw new KnowException(HttpStatusCode.Unauthorized, $"无效的token：本次登录已被废弃，原因可能是有其他设备登录");
        }

        private async Task<string> GetAccessTokenAsync(JWTPayload jwtPayLoad, CancellationToken ct = default)
        {
            var issuer = _configuration["JwtSettings:Issuer"]!;
            var audience = _configuration["JwtSettings:Audience"]!;
            var tokenExpirationMinutes = int.Parse(_configuration["JwtSettings:ExpireMinutes"]!);
            var refreshTokenExpirationHours = int.Parse(_configuration["JwtSettings:RefreshExpireHour"]!);
            var secretKey = _configuration["JwtSettings:SecretKey"]!;
            var creds = new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(secretKey)), SecurityAlgorithms.HmacSha256);
            var claims = jwtPayLoad.ToClaimList();
            var accessToken = Handler.CreateToken(new SecurityTokenDescriptor
            {
                Issuer = issuer,
                Audience = audience,
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(tokenExpirationMinutes),
                SigningCredentials = creds
            });
            return accessToken;
        }

        private async Task<string> GetRefreshTokenAsync(CancellationToken ct = default)
        {
            var bytes = RandomNumberGenerator.GetBytes(32);
            return WebEncoders.Base64UrlEncode(bytes);
        }


    }
}
