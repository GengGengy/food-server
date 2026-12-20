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

        Task<List<MessageResponse>> ReadMessageBatchByIdAsync(ReadMessageByIdModel readMessageByIdModel, CancellationToken ct = default);

        Task<List<MessageResponse>> ReadMessageBatchByCurrentUserIdAsync(CancellationToken ct = default);
    }
}
