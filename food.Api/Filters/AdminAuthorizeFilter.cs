using food.Application.Expand;
using food.Application.Infrastructure.Certification;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace food.Api.Filters
{
    public class AdminAuthorizeFilter : IAsyncAuthorizationFilter
    {
        private readonly ILogger<AdminAuthorizeFilter> _logger;
        private readonly IUserPermissionService _userPermissionService;

        public AdminAuthorizeFilter(ILogger<AdminAuthorizeFilter> logger, IUserPermissionService userPermissionService)
        {
            _logger = logger;
            _userPermissionService = userPermissionService;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            _logger.LogInformation("管理员权限过滤: path={Path}", context.HttpContext.Request.Path);
            if (context.HttpContext.User.Identity?.IsAuthenticated != true)
            {
                _logger.LogWarning("管理员权限过滤: 未认证 path={Path}", context.HttpContext.Request.Path);
                context.Result = new UnauthorizedResult();
                return;
            }

            var jwtPaloy = context.HttpContext.User.ToJWTPayload();
            var isAdmin = await _userPermissionService.CurrentUserIsAdminAsync(jwtPaloy, context.HttpContext.RequestAborted);
            if (!isAdmin)
            {
                _logger.LogWarning("管理员权限过滤: 拒绝 userId={UserId}, path={Path}", jwtPaloy.UserId, context.HttpContext.Request.Path);
                context.Result = new ForbidResult();
            }
        }
    }
}
