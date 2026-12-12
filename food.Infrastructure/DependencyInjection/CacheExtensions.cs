using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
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
            services.AddMemoryCache();

            services.AddSingleton<IConnectionMultiplexer>(_ =>
                ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis")!));

            services.AddStackExchangeRedisCache(options =>
            {
                options.ConnectionMultiplexerFactory = () =>
                    Task.FromResult(
                        services.BuildServiceProvider()
                            .GetRequiredService<IConnectionMultiplexer>());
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
