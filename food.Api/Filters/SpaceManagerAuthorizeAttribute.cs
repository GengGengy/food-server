using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace food.Api.Filters
{
    public class SpaceManagerAuthorizeAttribute : TypeFilterAttribute
    {
        public SpaceManagerAuthorizeAttribute()
            : base(typeof(SpaceManagerAuthorizeFilter)) {}
    }
}
