using food.Domain.Security;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Expand
{
    public static class HttpContextExpand
    {
        public static JWTPayload Current(this IHttpContextAccessor _accessor)
            => _accessor.HttpContext?.User is { Identity.IsAuthenticated: true } p
                ? p.ToJWTPayload()
                : new JWTPayload();
    }
}
