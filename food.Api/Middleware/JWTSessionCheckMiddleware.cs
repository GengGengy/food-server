using food.Application.Expand;
using food.Application.Infrastructure.Certification;
using System.Diagnostics;

namespace food.Api.Middleware
{
    public sealed class JwtRedisMiddleware(RequestDelegate next, ILogger<JwtRedisMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext httpContext, IJwtTokenManager jwtIssuer)
        {
            var claimsPrincipal = httpContext.User;
            var JWTPayload = claimsPrincipal.ToJWTPayload();
            await jwtIssuer.CheckTokenAbandonAsync(JWTPayload, httpContext.RequestAborted);
            await next(httpContext);
        }
    }
}
