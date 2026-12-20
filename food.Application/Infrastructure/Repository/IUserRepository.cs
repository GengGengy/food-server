using food.Application.Contracts.Requests.UserAndAuth;
using food.Domain.Entities;

namespace food.Application.Infrastructure.Repository
{
    public interface IUserRepository
    {
        Task<User> GetUserByEmail(string email, CancellationToken ct = default);

        Task<User> GetUserById(Guid id, CancellationToken ct = default);

        Task<List<User>> GetUserListByLastIdAsync(int pageSize, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
             bool? isAdmin = null, bool? isDelete = null, string search = null, CancellationToken ct = default);

        Task<List<Guid>> GetUserIdsBySearchAsync(string search, CancellationToken ct = default);

        Task<List<Guid>> GetAllUserIdsAsync(CancellationToken ct = default);

        /// <summary>
        /// 返回给定用户 id 中仍存在且未停用的用户 id
        /// </summary>
        Task<List<Guid>> GetActiveUserIdsAsync(IEnumerable<Guid> userIds, CancellationToken ct = default);

        Task<User> CreateUserAsync(string email, string password, string dispalyName, bool isAdmin = false, CancellationToken ct = default);

        Task<User> ModifyUserAsync(Guid userId, ModifyUserModel model, CancellationToken ct = default);

        Task<User> DeleteUserAsync(Guid userId, CancellationToken ct = default);

        Task<User> RestoreUserAsync(Guid userId, CancellationToken ct = default);

        Task<List<string>> GetAllAllowSendEmailByUserIdsAsync(IEnumerable<Guid> userIds, CancellationToken ct = default);
    }
}
