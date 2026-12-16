using food.Application.Expand;
using food.Application.Infrastructure;
using food.Application.Security;
namespace food.Api.Identity
{
    public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
    {
        public JWTPayload Current()
            => accessor.HttpContext?.User is { Identity.IsAuthenticated: true } p
                ? p.ToJWTPayload()
                : new JWTPayload();
    }
}
