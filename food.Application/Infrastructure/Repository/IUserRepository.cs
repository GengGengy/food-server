using food.Application.Contracts.Requests;
using food.Domain.Entities;

namespace food.Application.Infrastructure.Repository
{
    public interface IUserRepository
    {
        Task<User> GetUserByEmail(string email, CancellationToken ct = default);

        Task<User> GetUserById(Guid id, CancellationToken ct = default);

        Task<List<User>> GetUserListByLastIdAsync(int pageSize, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
             bool? isAdmin = null, bool? isDelete = null, CancellationToken ct = default);
    
        Task<User> CreateUserAsync(string email, string password, string dispalyName, bool isAdmin = false, CancellationToken ct = default);

        Task<User> ModifyUserAsync(Guid userId, ModifyUserModel model, CancellationToken ct = default);

        Task<User> DeleteUserAsync(Guid userId, CancellationToken ct = default);
    }
}
