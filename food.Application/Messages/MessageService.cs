using food.Application.Contracts.Requests.Message;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.Message;
using food.Application.Expand;
using food.Application.Helper;
using food.Application.Infrastructure;
using food.Application.Infrastructure.Cache;
using food.Application.Infrastructure.Mail;
using food.Application.Infrastructure.Repository;
using food.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using System.Net;

namespace food.Application.Messages
{
    public sealed class MessageService : IMessageService
    {
        private const int DefaultPageSize = 20;

        private readonly ILogger<MessageService> _logger;
        private readonly IMessageRepository _messageRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUserRepository _userRepository;
        private readonly ISpaceRepository _spaceRepository;
        private readonly IMessageUnreadCountStore _unreadCountStore;
        private readonly IMailProvide _mailProvide;
        private readonly ISpaceMemberRepository _spaceMemberRepository;

        public MessageService(ILogger<MessageService> logger, IMessageRepository messageRepository,
            ICurrentUser currentUser, IUserRepository userRepository, ISpaceRepository spaceRepository,
            IMessageUnreadCountStore unreadCountStore, IMailProvide mailProvide, ISpaceMemberRepository spaceMemberRepository)
        {
            _logger = logger;
            _messageRepository = messageRepository;
            _currentUser = currentUser;
            _userRepository = userRepository;
            _spaceRepository = spaceRepository;
            _unreadCountStore = unreadCountStore;
            _mailProvide = mailProvide;
            _spaceMemberRepository = spaceMemberRepository;
        }

        private (DateTimeOffset? createTime, Guid? id) DecodeCursor(string? cursor)
        {
            if (string.IsNullOrWhiteSpace(cursor)) return (null, null);
            try
            {
                return CursorCodecHelper.TimeIdDecode(cursor);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "非法游标，已忽略: cursor={Cursor}", cursor);
                return (null, null);
            }
        }

        public async Task<CursorTimeIdPageResponse<MessageResponse>> GetCurrentUserMessageByPageAsync(int pageSize, bool? read = null, string? cursor = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
            {
                _logger.LogWarning("GetCurrentUserMessageByPageAsync pageSize无效: {PageSize}，使用默认值", pageSize);
                pageSize = DefaultPageSize;
            }
            var (createTime, id) = DecodeCursor(cursor);
            var currentUserId = _currentUser.Current().UserId;
            _logger.LogInformation("GetCurrentUserMessageByPageAsync start: userId={UserId}, pageSize={PageSize}, read={Read}",
                currentUserId, pageSize, read);

            var allMessage = await _messageRepository.GetMessageListByLastIdAsync(pageSize, currentUserId, createTime, id, read, ct);
            _logger.LogInformation("GetCurrentUserMessageByPageAsync success: userId={UserId}, count={Count}", currentUserId, allMessage.Count);

            var lastMessage = allMessage.LastOrDefault();
            return new CursorTimeIdPageResponse<MessageResponse>(allMessage.Select(s => s.ToResponse()), lastMessage?.CreatedAt, lastMessage?.Id);
        }

        public async Task<int> GetUnReadMessageCountAsync(CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;

            // 先查 Redis 缓存，未命中再查数据库并回填缓存
            var cached = await _unreadCountStore.GetUnreadCountAsync(currentUserId, ct);
            if (cached.HasValue)
            {
                _logger.LogInformation("GetUnReadMessageCountAsync cache hit: userId={UserId}, count={Count}", currentUserId, cached.Value);
                return cached.Value;
            }

            var count = await _messageRepository.GetUnReadMessageCountAssync(currentUserId, ct);
            await _unreadCountStore.SetUnreadCountAsync(currentUserId, count, ct);
            _logger.LogInformation("GetUnReadMessageCountAsync cache miss, loaded from db: userId={UserId}, count={Count}", currentUserId, count);
            return count;
        }

        public async Task<List<MessageResponse>> SendMessageBatchAsync(SendMessageModel sendMessageModel, CancellationToken ct = default)
        {
            var currentUser = _currentUser.Current();
            if (!currentUser.IsAdmin)
                throw new KnowException(HttpStatusCode.Forbidden, "仅系统管理员可以发送站内消息");

            var currentUserId = currentUser.UserId;
            var title = (sendMessageModel.Title ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(title))
                throw new KnowException(HttpStatusCode.BadRequest, "消息标题不能为空");
            if (title.Length > 100)
                throw new KnowException(HttpStatusCode.BadRequest, "消息标题最多100字");

            var body = (sendMessageModel.Body ?? string.Empty).Trim();
            if (body.Length > 2000)
                throw new KnowException(HttpStatusCode.BadRequest, "消息内容最多2000字");

            var link = (sendMessageModel.Link ?? string.Empty).Trim();
            if (link.Length > 500)
                throw new KnowException(HttpStatusCode.BadRequest, "跳转链接最多500字");

            var spaceIds = (sendMessageModel.SpaceIds ?? Enumerable.Empty<Guid>())
                .Where(id => id != Guid.Empty).Distinct().ToList();
            var userIds = (sendMessageModel.UserIds ?? Enumerable.Empty<Guid>())
                .Where(id => id != Guid.Empty).Distinct().ToList();
            var allUser = sendMessageModel.AllUser;

            // 三种接收方式互斥：全部人员 > 指定空间 > 指定人员
            var modeCount = (allUser ? 1 : 0) + (spaceIds.Count > 0 ? 1 : 0) + (userIds.Count > 0 ? 1 : 0);
            if (modeCount == 0)
                throw new KnowException(HttpStatusCode.BadRequest, "请选择接收人：全部人员、指定空间或指定人员");
            if (modeCount > 1)
                throw new KnowException(HttpStatusCode.BadRequest, "全部人员、指定空间、指定人员三种发送方式互斥，请只选择一种");

            _logger.LogInformation("SendMessageBatchAsync start: adminId={AdminId}, allUser={AllUser}, spaceCount={SpaceCount}, userCount={UserCount}",
                currentUserId, allUser, spaceIds.Count, userIds.Count);

            List<Guid> recipients;
            if (allUser)
            {
                recipients = await _userRepository.GetAllUserIdsAsync(ct);
            }
            else if (spaceIds.Count > 0)
            {
                recipients = await _spaceMemberRepository.GetAllUserIdBySpaceIdSync(spaceIds, ct);
            }
            else
            {
                recipients = await _userRepository.GetActiveUserIdsAsync(userIds, ct);
                if (recipients.Count != userIds.Count)
                    throw new KnowException(HttpStatusCode.BadRequest, "部分接收人不存在或已停用，请刷新后重新选择");
            }

            recipients = recipients.Where(id => id != Guid.Empty).Distinct().ToList();
            if (recipients.Count == 0)
                throw new KnowException(HttpStatusCode.BadRequest, "所选范围内没有可接收消息的用户");

            var messageList = await _messageRepository.AddMessageAsync(currentUserId, recipients, title, body, link, ct);
            
            // 每位收件人新增 1 条未读消息：同步增加已缓存用户的未读数
            await _unreadCountStore.IncreaseUnreadCountManyAsync(recipients, 1, ct);

            var recipientEmailList = await _userRepository.GetAllAllowSendEmailByUserIdsAsync(recipients, ct);

            foreach (var batch in recipientEmailList.Chunk(50)) 
            {
                await _mailProvide.SendByYeahAsync(batch, title, body, ct);
            }

            _logger.LogInformation("SendMessageBatchAsync success: adminId={AdminId}, recipientCount={Count}", currentUserId, messageList.Count);
            
            return messageList.Select(s => s.ToResponse()).ToList();
        }

        public async Task<List<MessageResponse>> ReadMessageBatchByIdAsync(ReadMessageByIdModel readMessageByIdModel, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var ids = (readMessageByIdModel.MessageId ?? Enumerable.Empty<Guid>())
                .Where(id => id != Guid.Empty).Distinct().ToList();
            if (ids.Count == 0)
                throw new KnowException(HttpStatusCode.BadRequest, "消息ID不能为空");

            _logger.LogInformation("ReadMessageBatchByIdAsync start: userId={UserId}, count={Count}", currentUserId, ids.Count);
            var messageList = await _messageRepository.ModifyMessageReadAsync(currentUserId, ids, ct);

            if (messageList.Count > 0)
            {
                // 已缓存时原子减少未读数；缓存不存在时回源数据库后回填
                var cached = await _unreadCountStore.ChangeUnreadCountAsync(currentUserId, -messageList.Count, ct);
                if (!cached.HasValue)
                {
                    var dbCount = await _messageRepository.GetUnReadMessageCountAssync(currentUserId, ct);
                    await _unreadCountStore.SetUnreadCountAsync(currentUserId, dbCount, ct);
                }
            }

            _logger.LogInformation("ReadMessageBatchByIdAsync success: userId={UserId}, updated={Updated}", currentUserId, messageList.Count);
            return messageList.Select(s => s.ToResponse()).ToList();
        }

        public async Task<List<MessageResponse>> ReadMessageBatchByCurrentUserIdAsync(CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            _logger.LogInformation("ReadMessageBatchByCurrentUserIdAsync start: userId={UserId}", currentUserId);
            var messageList = await _messageRepository.ModifyAllMessageReadAsync(currentUserId, ct);

            // 全部标为已读后未读数必然为 0，直接同步缓存
            await _unreadCountStore.SetUnreadCountAsync(currentUserId, 0, ct);

            _logger.LogInformation("ReadMessageBatchByCurrentUserIdAsync success: userId={UserId}, updated={Updated}", currentUserId, messageList.Count);
            return messageList.Select(s => s.ToResponse()).ToList();
        }
    }
}
