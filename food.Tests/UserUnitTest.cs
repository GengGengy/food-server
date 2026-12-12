using food.Infrastructure.Database;
using food.Infrastructure.Database.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace food.Tests
{
    public class UserUnitTest : UnitTestBase
    {
        [Fact]
        public void AddUser()
        {
            var userService = GetService<IUserService>();
            var userId = userService.CreateUser("test@test.com", "geagshreawd=", "test");
            Assert.NotNull(userId);
        }
    }
}
