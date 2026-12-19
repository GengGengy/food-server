using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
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

        [Fact]
        public async Task GetUserByIdUseRawSql()
        {
            using var scope = _fixture.Provider.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var selectByIdSql = "SELECT * FROM users WHERE id = {0}::uuid FOR UPDATE";

            var strategy = db.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                var ts = await db.Database.BeginTransactionAsync();

                var user = await db.Users.FromSqlRaw(selectByIdSql, "01a28c4d-d19c-7d00-89e7-3ad5d53632cf").FirstOrDefaultAsync();


                await ts.CommitAsync();
            });
            // 执行测试
        }
    }
}
