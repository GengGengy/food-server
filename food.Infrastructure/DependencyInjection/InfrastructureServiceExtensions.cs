using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceExtensions
    {
        /// <summary>
        /// 注册所有基础设施服务：健康检查、缓存、认证、跨域。
        /// Api 层只需调用此方法，无需感知具体实现。
        /// </summary>
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddInfrastructureHealthChecks(configuration);
            services.AddInfrastructureCache(configuration);
            services.AddInfrastructureAuthentication(configuration);
            services.AddInfrastructureCors(configuration);

            return services;
        }
    }
}
