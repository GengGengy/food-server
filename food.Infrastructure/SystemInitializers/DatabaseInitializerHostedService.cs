using food.Application.Infrastructure.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace food.Infrastructure.SystemInitializers
{
    public sealed class DatabaseInitializerHostedService : IHostedService
    {
        private readonly IServiceProvider _services;
        private readonly IConfiguration _configuration;
        private readonly ILogger<DatabaseInitializerHostedService> _logger;

        public DatabaseInitializerHostedService(
            IServiceProvider services,
            IConfiguration configuration,
            ILogger<DatabaseInitializerHostedService> logger)
        {
            _services = services;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using var scope = _services.CreateScope();
            var userService = scope.ServiceProvider.GetRequiredService<IUserRepository>();
            var displayName = _configuration["InitSysAdmin:Name"]!;
            var email = _configuration["InitSysAdmin:Email"]!;
            var password = _configuration["InitSysAdmin:Password"]!;
            _logger.LogInformation($"SeedAdminAsync-displayName：{displayName}，email：{email}，password：{password}");

            var existSysUser = await userService.GetUserByEmail(email, cancellationToken);
            _logger.LogInformation($"SeedAdminAsync-existSysUser：{JsonSerializer.Serialize(existSysUser)}");

            if (existSysUser is null)
            {
                var createUser = await userService.CreateUserAsync(email, password, displayName, true, cancellationToken);
                _logger.LogInformation($"SeedAdminAsync-createUserId：{JsonSerializer.Serialize(createUser)}");
            }
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
