using food.Application.Infrastructure.Certification;
using System.Diagnostics;
using System.Text.Json;

namespace food.Api.Middleware
{
    public sealed class JwtRedisMiddleware(RequestDelegate next, ILogger<JwtRedisMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext httpContext, IJwtIssuer jwtIssuer)
        {
            var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
            var claimsPrincipal = httpContext.User;
            logger.LogInformation($"[{traceId}] From {httpContext.Request.Path}----claimsPrincipal：{JsonSerializer.Serialize(claimsPrincipal)}");
            await jwtIssuer.CheckTokenAbandon(claimsPrincipal);
            await next(httpContext);
        }
    }
}
