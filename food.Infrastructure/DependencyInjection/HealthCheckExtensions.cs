using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.DependencyInjection
{
    public static class HealthCheckExtensions
    {
        public static IServiceCollection AddInfrastructureHealthChecks(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddHealthChecks()
                .AddNpgSql(
                    configuration.GetConnectionString("PostgreSql")!,
                    name: "postgresql",
                    tags: new[] { "db" })
                .AddRedis(
                    configuration.GetConnectionString("Redis")!,
                    name: "redis",
                    tags: new[] { "cache" })
                .AddDiskStorageHealthCheck(setup =>
                {
                    setup.AddDrive(
                        configuration["SystemHealthCheck:Path"] ?? "/",
                        int.Parse(configuration["SystemHealthCheck:Disk"]!));
                }, name: "disk", tags: new[] { "system" })
                .AddProcessAllocatedMemoryHealthCheck(
                    maximumMegabytesAllocated: int.Parse(configuration["SystemHealthCheck:Memory"]!),
                    name: "memory",
                    tags: new[] { "system" });

            return services;
        }
    }
}
