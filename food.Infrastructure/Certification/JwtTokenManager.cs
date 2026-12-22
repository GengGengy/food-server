using food.Application.Expand;
using food.Application.Helper;
using food.Application.Infrastructure.Certification;
using food.Application.Infrastructure.Repository;
using food.Application.Security;
using food.Domain.Exceptions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Buffers.Text;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;

namespace food.Infrastructure.Certification
{
    public sealed class JwtTokenManager : IJwtTokenManager
    {
        private readonly IConfiguration _configuration;
        private static readonly JsonWebTokenHandler Handler = new JsonWebTokenHandler();
        private readonly IDatabase _redis;
        private readonly IMemoryCache _memoryCache;

        private readonly ILogger<JwtTokenManager> _logger;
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

        public JwtTokenManager(IConfiguration configuration, IConnectionMultiplexer connectionMultiplexer, IMemoryCache memoryCache, ILogger<JwtTokenManager> logger)
        {
            _configuration = configuration;
            _redis = connectionMultiplexer.GetDatabase();
            _memoryCache = memoryCache;
			_logger = logger;
        }

        public async Task<TokenModel> IssueAsync(Guid userId, string email, bool isAdmin, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var sessionId = Guid.NewGuid();
            var jwtId = Guid.NewGuid();
            var jwtPayload = new JWTPayload(userId, email, isAdmin, sessionId, jwtId);
            _logger.LogInformation($"IssueAsync-jwtPayload：{JsonSerializer.Serialize(jwtPayload)}");

            var accessToken = await GetAccessTokenAsync(jwtPayload, ct);
            var refreshToken = await GetRefreshTokenAsync(ct);
            _logger.LogInformation($"IssueAsync-accessToken：{accessToken}，refreshToken：{refreshToken}");

            int.TryParse(_configuration["JwtSettings:RefreshExpireHour"]!, out var refreshExpireHour);
            var refreshPayload = new RefreshPayload(userId, email, isAdmin, sessionId, refreshToken.ToHash_SHA256());
            _logger.LogInformation($"IssueAsync-refreshExpireHour：{refreshExpireHour}，refreshPayload：{JsonSerializer.Serialize(refreshPayload)}");

            //查到旧值再写回redis给session做黑名单
            var oldResult = await _redis.ScriptEvaluateAsync(
                SetWithGetScript,
                new RedisKey[] { CacheKeyHelper.GetRefreshTokenKey(userId) },
                new RedisValue[] { JsonSerializer.Serialize(refreshPayload), TimeSpan.FromHours(refreshExpireHour).TotalMilliseconds });
            _logger.LogInformation($"IssueAsync-oldResult：{JsonSerializer.Serialize(oldResult)}");


            if (!oldResult.IsNull)
            {
                var oldRefreshPayload = JsonSerializer.Deserialize<RefreshPayload>(oldResult.ToString());
                var oldSessionId = oldRefreshPayload.SessionId;
                _logger.LogInformation($"IssueAsync-oldRefreshPayload：{JsonSerializer.Serialize(oldRefreshPayload)}，oldSessionId：{oldSessionId}");

                var setAbandonSessionIdResult = await _redis.StringSetAsync(
                    CacheKeyHelper.GetAbandonSessionKey(oldSessionId), sessionId.ToString(),
                    TimeSpan.FromHours(refreshExpireHour));
                _logger.LogInformation($"IssueAsync-setAbandonSessionIdResult：{JsonSerializer.Serialize(setAbandonSessionIdResult)}");

            }

            return new TokenModel
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        public async Task<TokenModel> RefreshAsync(Guid userId, string refreshToken, Guid sessionId, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(refreshToken))
                throw new KnowException(HttpStatusCode.Unauthorized, "无效的RefreshToken：RefreshToken不能为空");

            var refreshPayloadResult = await _redis.StringGetAsync(CacheKeyHelper.GetRefreshTokenKey(userId));
            _logger.LogInformation($"RefreshAsync-refreshPayloadResult：{JsonSerializer.Serialize(refreshPayloadResult)}");

            if (refreshPayloadResult.IsNull)
                throw new KnowException(HttpStatusCode.Unauthorized, "无效的RefreshToken：不存在已有的登录信息");
            var refreshPayload = JsonSerializer.Deserialize<RefreshPayload>(refreshPayloadResult.ToString());
            // RefreshToken 为高熵随机串，统一使用无盐 SHA256；兼容历史版本用 email 作为盐生成的哈希，
            // 校验通过后会轮换为无盐哈希。
            var sessionMatches = sessionId != Guid.Empty && sessionId.Equals(refreshPayload.SessionId);
            var tokenMatches = IsRefreshTokenMatch(refreshToken, refreshPayload);
            if (!sessionMatches || !tokenMatches)
            {
                _logger.LogWarning(
                    "RefreshAsync rejected: userId={UserId}, sessionMatch={SessionMatch}, tokenMatch={TokenMatch}, incomingSessionId={IncomingSessionId}, storedSessionId={StoredSessionId}",
                    userId, sessionMatches, tokenMatches, sessionId, refreshPayload.SessionId);
                throw new KnowException(HttpStatusCode.Unauthorized, "无效的RefreshToken：当前SessionId或RefreshToken已过期或是无效的");
            }
            var jwtId = Guid.NewGuid();
            var jwtPayload = new JWTPayload(refreshPayload.UserId, refreshPayload.Email, refreshPayload.IsAdmin, refreshPayload.SessionId, jwtId);
            _logger.LogInformation($"RefreshAsync-jwtPayload：{JsonSerializer.Serialize(jwtPayload)}");

            var newAccessToken = await GetAccessTokenAsync(jwtPayload, ct);
            var newRefreshToken = await GetRefreshTokenAsync(ct);
            _logger.LogInformation($"RefreshAsync-newAccessToken：{newAccessToken}，newRefreshToken：{newRefreshToken}");

            refreshPayload.RefreshTokenHashSHA256 = newRefreshToken.ToHash_SHA256();
            var scriptEvaluateResult = await _redis.ScriptEvaluateAsync(
                KeepTtlSetScript,
                new RedisKey[] { CacheKeyHelper.GetRefreshTokenKey(userId) },
                new RedisValue[] { JsonSerializer.Serialize(refreshPayload) });
            _logger.LogInformation($"RefreshAsync-scriptEvaluateResult：{JsonSerializer.Serialize(scriptEvaluateResult)}");

            return new TokenModel
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }

        public async Task RevokeAsync(Guid userId, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            int.TryParse(_configuration["JwtSettings:RefreshExpireHour"]!, out var refreshExpireHour);
            var oldResult = await _redis.StringGetAsync(CacheKeyHelper.GetRefreshTokenKey(userId));
            _logger.LogInformation($"RevokeAsync-refreshExpireHour:{refreshExpireHour}，oldResult：{JsonSerializer.Serialize(oldResult)}");

            if (!oldResult.IsNull)
            {
                var oldRefreshPayload = JsonSerializer.Deserialize<RefreshPayload>(oldResult.ToString());
                var oldSessionId = oldRefreshPayload.SessionId;
                var keyDeleteResult = await _redis.KeyDeleteAsync(CacheKeyHelper.GetRefreshTokenKey(userId));
                var keySetResult = await _redis.StringSetAsync(
                    CacheKeyHelper.GetAbandonSessionKey(oldSessionId), oldSessionId.ToString(),
                    TimeSpan.FromHours(refreshExpireHour));
                _logger.LogInformation($"RevokeAsync-keyDeleteResult:{JsonSerializer.Serialize(keyDeleteResult)}，keySetResult：{JsonSerializer.Serialize(keySetResult)}");
            }
        }

        public async Task CheckTokenAbandonAsync(JWTPayload jwtPayload, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            _logger.LogInformation($"CheckTokenAbandonAsync-jwtPayload:{JsonSerializer.Serialize(jwtPayload)}");

            var abandonSessionCacheKey = CacheKeyHelper.GetAbandonSessionKey(jwtPayload.SessionId);
            _logger.LogInformation($"CheckTokenAbandonAsync-abandonSessionCacheKey:{abandonSessionCacheKey}");

            if (!_memoryCache.TryGetValue<string>(abandonSessionCacheKey, out var nextSessionId))
            {
                var abandonSessionResult = await _redis.StringGetAsync(abandonSessionCacheKey);
                _logger.LogInformation($"CheckTokenAbandonAsync-abandonSessionResult:{JsonSerializer.Serialize(abandonSessionResult)}");

                if (!abandonSessionResult.IsNull)
                {
                    nextSessionId = abandonSessionResult.ToString();
                    var ttl = await _redis.KeyTimeToLiveAsync(abandonSessionCacheKey);
                    _logger.LogInformation($"CheckTokenAbandonAsync-ttl:{JsonSerializer.Serialize(ttl)}");
                    if (ttl.HasValue)
                    {
                        var setMeoryCacheResult = _memoryCache.Set(abandonSessionCacheKey, nextSessionId, TimeSpan.FromTicks(ttl.Value.Ticks / 2));
                        _logger.LogInformation($"CheckTokenAbandonAsync-setMeoryCacheResult:{setMeoryCacheResult}");
                    }
                }
            }
            _logger.LogInformation($"CheckTokenAbandonAsync-nextSessionId:{nextSessionId}");


            if (!string.IsNullOrEmpty(nextSessionId))
                throw new KnowException(HttpStatusCode.Unauthorized, $"无效的token：本次登录已失效");
        }

        private static bool IsRefreshTokenMatch(string refreshToken, RefreshPayload refreshPayload)
        {
            if (string.IsNullOrEmpty(refreshPayload.RefreshTokenHashSHA256))
                return false;

            var currentHash = refreshToken.ToHash_SHA256();
            if (currentHash.Equals(refreshPayload.RefreshTokenHashSHA256, StringComparison.OrdinalIgnoreCase))
                return true;

            // 兼容旧版本 ToHash_SHA256(email) 写入的刷新令牌，避免升级后已登录用户立即失效
            if (!string.IsNullOrWhiteSpace(refreshPayload.Email))
            {
                var legacyHash = refreshToken.ToHash_SHA256(refreshPayload.Email);
                if (legacyHash.Equals(refreshPayload.RefreshTokenHashSHA256, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private async Task<string> GetAccessTokenAsync(JWTPayload jwtPayLoad, CancellationToken ct = default)
        {
            var issuer = _configuration["JwtSettings:Issuer"]!;
            var audience = _configuration["JwtSettings:Audience"]!;
            var tokenExpirationMinutes = int.Parse(_configuration["JwtSettings:ExpireMinutes"]!);
            var secretKey = _configuration["JwtSettings:SecretKey"]!;
            var creds = new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(secretKey)), SecurityAlgorithms.HmacSha256);
            var claims = jwtPayLoad.ToClaimList();
            _logger.LogInformation($"GetAccessTokenAsync-claims:{JsonSerializer.Serialize(claims)}");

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
            return Base64Url.EncodeToString(bytes);
        }
    }
}
