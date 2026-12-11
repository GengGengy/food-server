using food.Domain.Exceptions;
using System.Diagnostics;
using System.Net;

namespace food.Api.Middleware
{
    public sealed class GlobalRequestMiddleware(RequestDelegate next, ILogger<GlobalRequestMiddleware> log)
    {
        public async Task InvokeAsync(HttpContext httpContext)
        {
            var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
            try
            {
                await next(httpContext);
            }
            catch (KnowException e) // 已知异常
            {
                log.LogError(e, $"{e.Message} [{traceId}] From {httpContext.Request.Path}");
                httpContext.Response.StatusCode = e.HttpStatus;
                await httpContext.Response.WriteAsync($"traceId:{traceId}：{e.Message}");
            }
            catch (Exception e) // 系统异常
            {
                log.LogError(e, $"UNKNOW_EXCEPTION [{traceId}] From {httpContext.Request.Path}");
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await httpContext.Response.WriteAsync($"traceId:{traceId}：{e.Message}");
            }
        }
    }
}
