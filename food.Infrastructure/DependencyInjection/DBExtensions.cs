using food.Domain.Enum;
using food.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace food.Infrastructure.DependencyInjection
{
    public static class DBExtensions
    {
        public static IServiceCollection AddPostgreSQL(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var dataSourceBuilder = new NpgsqlDataSourceBuilder(
                configuration.GetConnectionString("PostgreSql"));

            //FLAG 注册枚举值
            dataSourceBuilder.MapEnum<UserRole>("user_role");
            dataSourceBuilder.MapEnum<UnitKind>("unit_kind");
            dataSourceBuilder.MapEnum<IngredientKind>("ingredient_kind");

            var dataSource = dataSourceBuilder.Build();
            services.AddSingleton(dataSource);

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(dataSource, npgsqlOptions =>
                {
                    //FLAG 注册枚举值
                    npgsqlOptions.MapEnum<UserRole>("user_role");
                    npgsqlOptions.MapEnum<UnitKind>("unit_kind");
                    npgsqlOptions.MapEnum<IngredientKind>("ingredient_kind");
                    npgsqlOptions.EnableRetryOnFailure(3);
                    npgsqlOptions.CommandTimeout(60);
                }));

            return services;
        }
    }
}
