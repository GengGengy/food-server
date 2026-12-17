namespace food.Api.Extensions
{
    public static class CorsExtensions
    {
        public static IServiceCollection AddApiCors(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

            services.AddCors(o => o.AddDefaultPolicy(p =>
            {
                if (allowedOrigins?.Contains("*") == true)
                {
                    p.SetIsOriginAllowed(_ => true)
                     .AllowAnyHeader()
                     .AllowAnyMethod()
                     .AllowCredentials();
                }
                else
                {
                    p.WithOrigins(allowedOrigins ?? Array.Empty<string>())
                     .AllowAnyHeader()
                     .AllowAnyMethod()
                     .AllowCredentials();
                }
            }));

            return services;
        }
    }
}
