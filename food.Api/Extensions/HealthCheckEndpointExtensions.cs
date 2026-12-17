using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace food.Api.Extensions
{
    public static class HealthCheckEndpointExtensions
    {
        public static WebApplication MapApiHealthChecks(this WebApplication app)
        {
            app.MapHealthChecks("/health");
            app.MapHealthChecks("/health/db", new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains(HealthCheckTags.Database)
            });
            app.MapHealthChecks("/health/cache", new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains(HealthCheckTags.Cache)
            });
            app.MapHealthChecks("/health/system", new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains(HealthCheckTags.System)
            });
            return app;
        }
    }
}
