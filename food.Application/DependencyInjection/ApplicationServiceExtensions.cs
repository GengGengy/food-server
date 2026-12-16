using food.Application.Auth;
using Microsoft.Extensions.DependencyInjection;

namespace food.Application
{
    public static class ApplicationServiceExtensions
    {
        /// <summary>
        /// 注册 Application 层的用例服务，由 Api 组合根调用。
        /// </summary>
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthenticator, Authenticator>();
            return services;
        }
    }
}
