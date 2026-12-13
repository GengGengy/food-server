using food.Domain.Entities;
using food.Infrastructure.Database;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.SystemInitializers
{
    public static class DBInitializer
    {
        public static async Task SeedAdminAsync(this IServiceProvider services, IConfiguration configuration, ILogger logger)
        {
            using var scope = services.CreateScope();
            var userService = scope.ServiceProvider.GetRequiredService<IUserService>();
            var displayName = configuration["InitSysAdmin:Name"]!;
            var email = configuration["InitSysAdmin:Email"]!;
            var password = configuration["InitSysAdmin:Password"]!;

            var existSysUser = await userService.GetUserByEmail(email);

            if(existSysUser is null)
            {
                var createUserId = await userService.CreateUserAsync(email, password, displayName, true);
            }
        }
    }
}
