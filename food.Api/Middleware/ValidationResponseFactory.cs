using Microsoft.AspNetCore.Mvc;

namespace food.Api.Middleware
{
    /// <summary>
    /// 统一处理模型绑定/校验失败时的响应格式
    /// </summary>
    public static class ValidationResponseFactory
    {
        public static IActionResult CreateResponse(ActionContext context)
        {
            var fieldErrors = context.ModelState
                .Where(e => e.Value != null && e.Value.Errors.Count > 0)
                .ToDictionary(
                    kvp => char.ToLowerInvariant(kvp.Key[0]) + kvp.Key[1..],
                    kvp => kvp.Value!.Errors.First().ErrorMessage
                ).Select(s => $"{s.Key}:{s.Value}");

            var responseBody = $"请求参数校验失败：{string.Join(";", fieldErrors)}";

            return new BadRequestObjectResult(responseBody);
        }
    }
}
