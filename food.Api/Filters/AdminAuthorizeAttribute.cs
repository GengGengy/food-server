using Microsoft.AspNetCore.Mvc;

namespace food.Api.Filters
{
    public class AdminAuthorizeAttribute : TypeFilterAttribute
    {
        public AdminAuthorizeAttribute()
            : base(typeof(AdminAuthorizeFilter)) { }
    }
}
