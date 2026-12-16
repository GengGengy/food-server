using food.Application.Infrastructure.Repository;
using food.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace food.Tests
{
    public class UserUnitTest : IClassFixture<ServiceProviderFixture>
    {
        private readonly ServiceProviderFixture _fixture;

        // xUnit 框架会自动通过构造函数把这个 Fixture “注入”给你
        public UserUnitTest(ServiceProviderFixture fixture)
        {
            _fixture = fixture;
        }


        [Fact]
        public async Task AddUser()
        {
            using var scope = _fixture.Provider.CreateScope();

            var userService = scope.ServiceProvider.GetRequiredService<IUserRepository>();

            // 执行测试
            await userService.CreateUserAsync("test@test.com", "321321", "123");
        }
    }
}
