using Microsoft.AspNetCore.Mvc;

namespace food.Api.Filters
{
    public class SpaceAuthorizeAttribute : TypeFilterAttribute
    {
        public SpaceAuthorizeAttribute()
            : base(typeof(SpaceAuthorizeFilter)) { }
    }
}
