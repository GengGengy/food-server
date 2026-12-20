using food.Application.Expand;
using food.Application.Infrastructure.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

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
            _logger.LogInformation("SeedAdmin start: displayName={DisplayName}, email={Email}", displayName, email);

            var existSysUser = await userService.GetUserByEmail(email, cancellationToken);
            _logger.LogInformation("SeedAdmin 已存在账号: found={Found}", existSysUser is not null);

            if (existSysUser is null)
            {
                var createUser = await userService.CreateUserAsync(email, password.ToHash_SHA256(email.ToLowerInvariant()), displayName, true, cancellationToken);
                _logger.LogInformation("SeedAdmin 创建账号成功: userId={UserId}", createUser.Id);
            }
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
