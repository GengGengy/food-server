using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.DependencyInjection
{
    public static class CacheExtensions
    {
        public static IServiceCollection AddInfrastructureCache(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Redis 分布式缓存
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration.GetConnectionString("Redis");
            });

            // HybridCache（本地 + 分布式两级缓存）
            services.AddHybridCache(o =>
            {
                o.MaximumKeyLength = 1024;
                o.MaximumPayloadBytes = 1024 * 1024; // 1MB
                o.DefaultEntryOptions = new()
                {
                    Expiration = TimeSpan.FromSeconds(30),
                    LocalCacheExpiration = TimeSpan.FromSeconds(10),
                };
            });

            return services;
        }
    }
}
