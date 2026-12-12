using food.Infrastructure.Database;
using food.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Tests
{
    public abstract class UnitTestBase : IDisposable
    {
        private readonly ServiceProvider _provider;

        protected UnitTestBase()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            services.AddInfrastructure(config, null);
            _provider = services.BuildServiceProvider();
        }

        protected T GetService<T>() where T : notnull
        {
            var scope = _provider.CreateScope();
            return scope.ServiceProvider.GetRequiredService<T>();
        }

        protected (T Service, IServiceScope Scope) GetScopedService<T>() where T : notnull
        {
            var scope = _provider.CreateScope();
            return (scope.ServiceProvider.GetRequiredService<T>(), scope);
        }

        public void Dispose()
        {
            _provider.Dispose();
        }
    }
}
