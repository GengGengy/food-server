using food.Application.Contracts.Requests.Message;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.Message;
using food.Application.Infrastructure;
using food.Application.Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Messages
{
    public interface IMessageService
    {
        Task<CursorTimeIdPageResponse<MessageResponse>> GetCurrentUserMessageByPageAsync(int pageSize, bool? read = null
            , string? cursor = null, CancellationToken ct = default);

        Task<int> GetUnReadMessageCountAsync(CancellationToken ct = default);

        Task<List<MessageResponse>> SendMessageBatchAsync(SendMessageModel sendMessageModel, CancellationToken ct = default);

        /// <summary>
        /// 发送系统通知类消息（不校验管理员权限、不发邮件），用于邀请、成员变更等内部通知。
        /// </summary>
        Task<List<MessageResponse>> SendSystemMessageAsync(Guid createdBy, IEnumerable<Guid> userIds, string title, string body,
            string link, CancellationToken ct = default);

        Task<List<MessageResponse>> ReadMessageBatchByIdAsync(ReadMessageByIdModel readMessageByIdModel, CancellationToken ct = default);

        Task<List<MessageResponse>> ReadMessageBatchByCurrentUserIdAsync(CancellationToken ct = default);
    }
}
