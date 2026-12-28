using food.Domain.Entities;

namespace food.Application.Infrastructure.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email, bool? isDelete = null, CancellationToken ct = default);

        Task<User?> GetUserByIdAsync(Guid id, bool? isDelete = null, CancellationToken ct = default);

        Task<List<User>> GetUserListByLastIdAsync(int pageSize, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
             bool? isAdmin = null, bool? isDelete = null, string search = null, CancellationToken ct = default);

        Task<List<Guid>> GetUserIdsBySearchAsync(string search, bool? isDelete = null, CancellationToken ct = default);

        Task<List<Guid>> GetAllUserIdsAsync(bool? isDelete = null, CancellationToken ct = default);

        Task<User> CreateUserAsync(string email, string passwordHash, string dispalyName, bool isAdmin = false, CancellationToken ct = default);

        Task<User?> ModifyUserAsync(Guid userId, string displayName, string? passwordHash = null, bool? allowEmail = null, CancellationToken ct = default);

        Task<User?> DeleteUserAsync(Guid userId, CancellationToken ct = default);

        Task<User?> RestoreUserAsync(Guid userId, CancellationToken ct = default);

        Task<List<string>> GetAllAllowSendEmailByUserIdsAsync(IEnumerable<Guid> userIds, CancellationToken ct = default);
    }
}
