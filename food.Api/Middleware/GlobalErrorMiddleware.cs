using food.Domain.Exceptions;
using System.Diagnostics;
using System.Net;

namespace food.Api.Middleware
{
    public sealed class GlobalErrorMiddleware(RequestDelegate next, ILogger<GlobalErrorMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext httpContext)
        {
            var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
            logger.LogInformation("请求开始: {Method} {Path} traceId={TraceId}", httpContext.Request.Method, httpContext.Request.Path, traceId);
            try
            {
                await next(httpContext);
            }
            catch (KnowException e) // 已知异常
            {
                logger.LogWarning(e, "KNOW_EXCEPTION[{TraceId}] From {Path}", traceId, httpContext.Request.Path);
                httpContext.Response.StatusCode = e.HttpStatus;
                await httpContext.Response.WriteAsync(e.Message);
            }
            catch (Exception e) // 系统异常
            {
                logger.LogError(e, "UNKNOW_EXCEPTION [{TraceId}] From {Path}", traceId, httpContext.Request.Path);
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await httpContext.Response.WriteAsync($"traceId:{traceId}：{e.Message}");
            }
        }
    }
}
