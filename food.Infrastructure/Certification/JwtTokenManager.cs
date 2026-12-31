using food.Application.Expand;
using food.Application.Infrastructure.Cache;
using food.Application.Infrastructure.Certification;
using food.Application.Security;
using food.Domain.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Buffers.Text;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;

namespace food.Infrastructure.Certification
{
    public sealed class JwtTokenManager : IJwtTokenManager
    {
        private readonly IConfiguration _configuration;
        private readonly IJwtTokenStore _jwtTokenStore;
        private readonly ILogger<JwtTokenManager> _logger;
        private static readonly JsonWebTokenHandler Handler = new JsonWebTokenHandler();

        public JwtTokenManager(
            IConfiguration configuration,
            IJwtTokenStore jwtTokenStore,
            ILogger<JwtTokenManager> logger)
        {
            _configuration = configuration;
            _jwtTokenStore = jwtTokenStore;
            _logger = logger;
        }

        public async Task<TokenModel> IssueAsync(Guid userId, string email, bool isAdmin, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var sessionId = Guid.NewGuid();
            var jwtId = Guid.NewGuid();
            var jwtPayload = new JWTPayload(userId, email, isAdmin, sessionId, jwtId);

            var accessToken = GetAccessTokenAsync(jwtPayload);
            var refreshToken = GetRefreshTokenAsync();

            _ = int.TryParse(_configuration["JwtSettings:RefreshExpireHour"]!, out var refreshExpireHour);
            var refreshTtl = TimeSpan.FromHours(refreshExpireHour);
            var refreshPayload = new RefreshPayload(userId, email, isAdmin, sessionId, refreshToken.ToHash_SHA256());

            // 查到旧值再写回 Redis 给旧 session 做黑名单
            var oldRefreshPayload = await _jwtTokenStore.ReplaceRefreshPayloadAsync(userId, refreshPayload, refreshTtl, ct);
            if (oldRefreshPayload is not null)
            {
                await _jwtTokenStore.MarkSessionAbandonedAsync(oldRefreshPayload.SessionId, sessionId.ToString(), refreshTtl, ct);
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

            var refreshPayload = await _jwtTokenStore.GetRefreshPayloadAsync(userId, ct);
            if (refreshPayload is null)
                throw new KnowException(HttpStatusCode.Unauthorized, "无效的RefreshToken：不存在已有的登录信息");

            // RefreshToken 为高熵随机串，统一使用无盐 SHA256；兼容历史版本用 email 作为盐生成的哈希，
            // 校验通过后会轮换为无盐哈希。
            var sessionMatches = sessionId != Guid.Empty && sessionId.Equals(refreshPayload.SessionId);
            var tokenMatches = IsRefreshTokenMatch(refreshToken, refreshPayload);
            if (!sessionMatches || !tokenMatches)
            {
                _logger.LogWarning("Refresh rejected: userId={UserId}, sessionMatch={SessionMatch}, tokenMatch={TokenMatch}",
                    userId, sessionMatches, tokenMatches);
                throw new KnowException(HttpStatusCode.Unauthorized, "无效的RefreshToken：当前SessionId或RefreshToken已过期或是无效的");
            }

            var jwtId = Guid.NewGuid();
            var jwtPayload = new JWTPayload(refreshPayload.UserId, refreshPayload.Email, refreshPayload.IsAdmin, refreshPayload.SessionId, jwtId);

            var newAccessToken = GetAccessTokenAsync(jwtPayload);
            var newRefreshToken = GetRefreshTokenAsync();

            refreshPayload.RefreshTokenHashSHA256 = newRefreshToken.ToHash_SHA256();
            await _jwtTokenStore.UpdateRefreshPayloadKeepTtlAsync(userId, refreshPayload, ct);

            return new TokenModel
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }

        public async Task RevokeAsync(Guid userId, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            _ = int.TryParse(_configuration["JwtSettings:RefreshExpireHour"]!, out var refreshExpireHour);
            var oldRefreshPayload = await _jwtTokenStore.GetRefreshPayloadAsync(userId, ct);

            if (oldRefreshPayload is not null)
            {
                var oldSessionId = oldRefreshPayload.SessionId;
                await _jwtTokenStore.DeleteRefreshPayloadAsync(userId, ct);
                await _jwtTokenStore.MarkSessionAbandonedAsync(
                    oldSessionId, oldSessionId.ToString(), TimeSpan.FromHours(refreshExpireHour), ct);
            }
        }

        public async Task CheckTokenAbandonAsync(JWTPayload jwtPayload, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var isAbandoned = await _jwtTokenStore.IsSessionAbandonedAsync(jwtPayload.SessionId, ct);
            if (isAbandoned)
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

        private string GetAccessTokenAsync(JWTPayload jwtPayLoad)
        {
            var issuer = _configuration["JwtSettings:Issuer"]!;
            var audience = _configuration["JwtSettings:Audience"]!;
            var tokenExpirationMinutes = int.Parse(_configuration["JwtSettings:ExpireMinutes"]!);
            var secretKey = _configuration["JwtSettings:SecretKey"]!;
            var creds = new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(secretKey)), SecurityAlgorithms.HmacSha256);
            var claims = jwtPayLoad.ToClaimList();

            return Handler.CreateToken(new SecurityTokenDescriptor
            {
                Issuer = issuer,
                Audience = audience,
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(tokenExpirationMinutes),
                SigningCredentials = creds
            });
        }

        private static string GetRefreshTokenAsync()
        {
            var bytes = RandomNumberGenerator.GetBytes(32);
            return Base64Url.EncodeToString(bytes);
        }
    }
}
