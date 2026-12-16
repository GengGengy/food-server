using food.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace food.Tests
{
    public class ServiceProviderFixture : IDisposable
    {
        public ServiceProvider Provider { get; }

        public ServiceProviderFixture()
        {
            var services = new ServiceCollection();
            services.AddLogging();

            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettingsTest.json", optional: false)
                .Build();

            services.AddInfrastructure(config, null);
            Provider = services.BuildServiceProvider();
        }

        public void Dispose() => Provider.Dispose();
    }
}
