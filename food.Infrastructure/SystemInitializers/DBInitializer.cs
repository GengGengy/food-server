using food.Domain.Entities;
using food.Infrastructure.Database;
using food.Infrastructure.Database.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace food.Infrastructure.SystemInitializers
{
    public static class DBInitializer
    {
        public static async Task SeedAdminAsync(this IServiceProvider services, IConfiguration configuration, ILogger logger)
        {
            using var scope = services.CreateScope();
            var userService = scope.ServiceProvider.GetRequiredService<UserRepository>();
            var displayName = configuration["InitSysAdmin:Name"]!;
            var email = configuration["InitSysAdmin:Email"]!;
            var password = configuration["InitSysAdmin:Password"]!;
            logger.LogInformation($"SeedAdminAsync-displayName：{displayName}，email：{email}，password：{password}");
            var existSysUser = await userService.GetUserByEmail(email);
            logger.LogInformation($"SeedAdminAsync-existSysUser：{JsonSerializer.Serialize(existSysUser)}");

            if (existSysUser is null)
            {
                var createUser = await userService.CreateUserAsync(email, password, displayName, true);
                logger.LogInformation($"SeedAdminAsync-createUserId：{JsonSerializer.Serialize(createUser)}");
            }
        }
    }
}
