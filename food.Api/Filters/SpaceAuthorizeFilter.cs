using food.Application.Expand;
using food.Application.Infrastructure.Certification;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace food.Api.Filters
{
    public class SpaceAuthorizeFilter : IAsyncAuthorizationFilter
    {
        private readonly ILogger<SpaceAuthorizeFilter> _logger;
        private readonly IUserPermissionService _userPermissionService;

        public SpaceAuthorizeFilter(ILogger<SpaceAuthorizeFilter> logger, IUserPermissionService userPermissionService)
        {
            _logger = logger;
            _userPermissionService = userPermissionService;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            _logger.LogInformation("空间成员权限过滤: path={Path}", context.HttpContext.Request.Path);
            if (context.HttpContext.User.Identity?.IsAuthenticated != true)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var jwtPaloy = context.HttpContext.User.ToJWTPayload();
            if (jwtPaloy.IsAdmin)
                return;

            var spaceIdStr = context.RouteData.Values["spaceId"]?.ToString();
            if (Guid.TryParse(spaceIdStr, out var spaceId))
            {
                var isManager = await _userPermissionService.CurrentUserIsInSpaceAsync(jwtPaloy, spaceId, context.HttpContext.RequestAborted);
                if (!isManager)
                    context.Result = new ForbidResult();
            }
            else
            {
                context.Result = new BadRequestResult();
            }
        }
    }
}
