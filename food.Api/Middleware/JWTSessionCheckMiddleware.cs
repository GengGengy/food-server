using food.Application.Auth;
using food.Domain.Constants;
using food.Infrastructure.Helper;
using StackExchange.Redis;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;

namespace food.Api.Middleware
{
    public sealed class JwtRedisMiddleware(RequestDelegate next, ILogger<JwtRedisMiddleware> logger)
    {
        public async Task InvokeAsync(
            HttpContext httpContext,
            IConnectionMultiplexer redis,
            IJwtIssuer jwtIssuer)   // 直接注入 Redis
        {
            var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
            var claimsPrincipal = httpContext.User;
            logger.LogInformation($"[{traceId}] From {httpContext.Request.Path}----claimsPrincipal：{JsonSerializer.Serialize(claimsPrincipal)}");
            await jwtIssuer.CheckTokenAbandon(claimsPrincipal);
            await next(httpContext);
        }
    }
}
