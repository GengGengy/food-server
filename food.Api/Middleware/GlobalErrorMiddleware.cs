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
            try
            {
                await next(httpContext);
            }
            catch (KnowException e) // 已知业务异常：仅记录摘要，不输出堆栈
            {
                logger.LogWarning("KNOW_EXCEPTION[{TraceId}] {Method} {Path}: {Message}",
                    traceId, httpContext.Request.Method, httpContext.Request.Path, e.Message);
                httpContext.Response.StatusCode = e.HttpStatus;
                await httpContext.Response.WriteAsync(e.Message);
            }
            catch (Exception e) // 系统异常：保留完整堆栈便于排查
            {
                logger.LogError(e, "UNKNOW_EXCEPTION[{TraceId}] {Method} {Path}",
                    traceId, httpContext.Request.Method, httpContext.Request.Path);
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await httpContext.Response.WriteAsync($"traceId:{traceId}：{e.Message}");
            }
        }
    }
}
