using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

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
                options.Configuration = configuration.GetConnectionString("Redis")!;
            });

            // L1 + L2 混合缓存
            services.AddHybridCache(options =>
            {
                options.DefaultEntryOptions = new HybridCacheEntryOptions
                {
                    Expiration = TimeSpan.FromMinutes(5),        // L2 过期
                    LocalCacheExpiration = TimeSpan.FromSeconds(30) // L1 过期（短于 L2）
                };
            });

            return services;
        }
    }
}
