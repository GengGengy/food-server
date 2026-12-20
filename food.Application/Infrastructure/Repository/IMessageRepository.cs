using food.Domain.Entities;

namespace food.Application.Infrastructure.Repository
{
    public interface IMessageRepository
    {
        Task<List<Message>> GetMessageListByLastIdAsync(int pageSize, Guid userId, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isRead = null, CancellationToken ct = default);

        Task<int> GetUnReadMessageCountAssync(Guid userId, CancellationToken ct = default);

        Task<List<Message>> AddMessageAsync(Guid createdBy, IEnumerable<Guid> userIds, string title, string body, string link, CancellationToken ct = default);

        /// <summary>
        /// 将当前用户指定且未读的消息标记为已读，不会影响其他用户的消息
        /// </summary>
        Task<List<Message>> ModifyMessageReadAsync(Guid userId, IEnumerable<Guid> messageIds, CancellationToken ct = default);

        /// <summary>
        /// 将当前用户全部未读消息标记为已读
        /// </summary>
        Task<List<Message>> ModifyAllMessageReadAsync(Guid userId, CancellationToken ct = default);
    }
}
