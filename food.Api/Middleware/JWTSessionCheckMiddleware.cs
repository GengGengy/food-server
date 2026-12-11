using food.Application.Auth;
using food.Domain.Constants;
using food.Infrastructure.Helper;
using StackExchange.Redis;
using System.IdentityModel.Tokens.Jwt;

namespace food.Api.Middleware
{
    public sealed class JwtRedisMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtRedisMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context,
            IConnectionMultiplexer redis,
            IJwtIssuer jwtIssuer)   // 直接注入 Redis
        {
            var claimsPrincipal = context.User;
            await jwtIssuer.CheckTokenAbandon(claimsPrincipal);
            await _next(context);
        }
    }
}
