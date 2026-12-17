namespace food.Api.Extensions
{
    public static class HealthCheckTags
    {
        public const string Database = "db";
        public const string Cache = "cache";
        public const string System = "system";
    }

    public static class HealthCheckExtensions
    {
        public static IServiceCollection AddApiHealthChecks(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddHealthChecks()
                .AddNpgSql(
                    configuration.GetConnectionString("PostgreSql")!,
                    name: "postgresql",
                    tags: new[] { HealthCheckTags.Database })
                .AddRedis(
                    configuration.GetConnectionString("Redis")!,
                    name: "redis",
                    tags: new[] { HealthCheckTags.Cache })
                .AddDiskStorageHealthCheck(setup =>
                {
                    setup.AddDrive(
                        configuration["SystemHealthCheck:Path"] ?? "/",
                        int.Parse(configuration["SystemHealthCheck:Disk"]!));
                }, name: "disk", tags: new[] { HealthCheckTags.System })
                .AddProcessAllocatedMemoryHealthCheck(
                    maximumMegabytesAllocated: int.Parse(configuration["SystemHealthCheck:Memory"]!),
                    name: "memory",
                    tags: new[] { HealthCheckTags.System });

            return services;
        }
    }
}
