using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.SystemInitializers
{
    public static class SystemInitializer
    {
        public static async Task InitSystem(
            this IServiceProvider services)
        {
            var logger = services.GetRequiredService<ILogger<SystemInitializerLogger>>();
            var configuration = services.GetRequiredService<IConfiguration>();
            await services.SeedAdminAsync(configuration, logger);
            await StaticInitializer.InitStaticDep(configuration);
        }
    }

    public class SystemInitializerLogger { }

}
