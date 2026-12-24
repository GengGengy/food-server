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
            if (context.HttpContext.User.Identity?.IsAuthenticated != true)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var jwtPaloy = context.HttpContext.User.ToJWTPayload();
            var isAdmin = await _userPermissionService.CurrentUserIsAdminAsync(jwtPaloy, context.HttpContext.RequestAborted);
            if (!isAdmin)
            {
                context.Result = new ForbidResult();
            }
        }
    }
}
