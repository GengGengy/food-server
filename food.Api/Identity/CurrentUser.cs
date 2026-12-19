using food.Application.Expand;
using food.Application.Infrastructure;
using food.Application.Security;
using food.Domain.Exceptions;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Security.Claims;
namespace food.Api.Identity
{
    public sealed class CurrentUser(IHttpContextAccessor accessor, IConfiguration configuration) : ICurrentUser
    {
        public JWTPayload Current()
            => accessor.HttpContext?.User is { Identity.IsAuthenticated: true } p
                ? p.ToJWTPayload()
                : new JWTPayload();

        public JWTPayload CurrentAllowExpired()
        {
            var http = accessor.HttpContext;
            if (http?.User is { Identity.IsAuthenticated: true } p)
                return p.ToJWTPayload();

            var header = http?.Request.Headers.Authorization.ToString();
            if (string.IsNullOrWhiteSpace(header) ||
                !header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return new JWTPayload();

            var token = header["Bearer ".Length..].Trim();
            var result = new JsonWebTokenHandler().ValidateTokenAsync(token,
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuration["JwtSettings:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = configuration["JwtSettings:Audience"],
                    ValidateLifetime = false, //忽略 exp
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Convert.FromBase64String(configuration["JwtSettings:SecretKey"]!)),
                    ClockSkew = TimeSpan.Zero
                }).GetAwaiter().GetResult();

            if (!result.IsValid)
                throw new KnowException(HttpStatusCode.Unauthorized, "无效的token");

            return new ClaimsPrincipal(result.ClaimsIdentity).ToJWTPayload();
        }
    }
}
