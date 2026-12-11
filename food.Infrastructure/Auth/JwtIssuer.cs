using food.Application.Auth;
using food.Domain.Security;
using food.Infrastructure.Expand;
using food.Infrastructure.Helper;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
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

        private const string SetWithGetScript = @"
local old = redis.call('GET', KEYS[1])
redis.call('SET', KEYS[1], ARGV[1], 'PX', ARGV[2])
return old";

        public JwtIssuer(IConfiguration configuration, IConnectionMultiplexer connectionMultiplexer)
        {
            _configuration = configuration;
            _redis = connectionMultiplexer.GetDatabase();
        }

        public async Task<TokenModel> IssueAsync(IssueModel loginModel, CancellationToken ct = default)
        {
            //TODO 查库
            var userId = string.Empty;
            var email = string.Empty;
            var displayName = string.Empty;
            var admin = false;
            var sessionId = Guid.NewGuid();
            var jwtId = Guid.NewGuid();
            var jwtPayload = new JWTPayload(userId, email, displayName, admin, sessionId, jwtId);

            var accessToken = await GetAccessTokenAsync(jwtPayload, ct);
            var refreshToken = await GetRefreshTokenAsync(ct);

            int.TryParse(_configuration["JwtSettings:RefreshExpireHour"]!, out var refreshExpireHour);
            var refreshPayload = new RefreshPayload(userId, email, displayName, admin, sessionId);

            var result = await _redis.ScriptEvaluateAsync(
                SetWithGetScript,
                new RedisKey[] { CacheKeyHelper.GetRefreshTokenKey(userId) },
                new RedisValue[] { JsonSerializer.Serialize(refreshPayload), TimeSpan.FromHours(refreshExpireHour).TotalMilliseconds});

            var oldValue = result.IsNull ? null : (string)result!;

            //查到旧值再写回redis给session做黑名单

            return new TokenModel
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        public async Task<TokenModel> RefreshAsync(string refreshToken, CancellationToken ct = default)
        {

        }
        
        public async Task RevokeAsync(string userId, CancellationToken ct = default)
        {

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
