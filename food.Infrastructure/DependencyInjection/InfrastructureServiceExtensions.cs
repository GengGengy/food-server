using food.Infrastructure;
using food.Infrastructure.SystemInitializers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace food.Infrastructure.DependencyInjection
{
    /// <summary>
    /// 只注册与宿主无关的基础设施：缓存、数据库、仓储与邮件。
    /// Web 宿主关注点（认证、CORS、健康检查、日志）由 Api 自行配置。
    /// </summary>
    public static class InfrastructureServiceExtensions
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddInfrastructureCache(configuration);
            services.ServicesRegister();
            services.AddPostgreSQL(configuration);
            services.Insert(0, ServiceDescriptor.Singleton<IHostedService, DatabaseInitializerHostedService>());
            return services;
        }
    }
}
