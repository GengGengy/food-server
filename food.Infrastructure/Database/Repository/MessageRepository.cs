using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using food.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Net;

namespace food.Infrastructure.Database.Repository
{
    //TODO 优化代码、sql、日志

    public sealed class MessageRepository : IMessageRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<MessageRepository> _logger;
        private readonly IUserRepository _userRepository;

        public MessageRepository(AppDbContext db, ILogger<MessageRepository> logger, IUserRepository userRepository)
        {
            _db = db;
            _logger = logger;
            _userRepository = userRepository;
        }

        public async Task<List<Message>> GetMessageListByLastIdAsync(int pageSize, Guid userId, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isRead = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
            {
                _logger.LogWarning("GetMessageListByLastIdAsync pageSize无效: {PageSize}，使用默认值20", pageSize);
                pageSize = 20;
            }
            if ((lastCreateTime != null && lastId == null) || (lastCreateTime == null && lastId != null) || (lastCreateTime != default && lastId == default) || (lastCreateTime == default && lastId != default))
            {
                _logger.LogWarning("GetMessageListByLastIdAsync cursor不完整，忽略cursor: time={Time}, id={Id}", lastCreateTime, lastId);
                lastCreateTime = null;
                lastId = null;
            }

            _logger.LogInformation("GetMessageListByLastIdAsync start: userId={UserId}, pageSize={PageSize}, isRead={IsRead}",
                userId, pageSize, isRead);

            var query = _db.Messages
                .Include(i => i.Creator)
                .AsNoTracking()
                .Where(w => w.UserId.Equals(userId));

            if (isRead.HasValue)
            {
                query = isRead.Value
                    ? query.Where(w => w.ReadAt != null)
                    : query.Where(w => w.ReadAt == null);
            }

            if (lastId.HasValue && lastCreateTime.HasValue)
            {
                query = query.Where(w =>
                    w.CreatedAt < lastCreateTime.Value || (w.CreatedAt == lastCreateTime && w.Id < lastId.Value));
            }

            var messageList = await query
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Take(pageSize)
                .ToListAsync(ct);

            _logger.LogInformation("GetMessageListByLastIdAsync success: userId={UserId}, count={Count}", userId, messageList.Count);
            return messageList;
        }

        public async Task<int> GetUnReadMessageCountAssync(Guid userId, CancellationToken ct = default)
        {
            var unreadMessageCount = await _db.Messages.CountAsync(c => c.UserId.Equals(userId) && c.ReadAt == null, ct);
            _logger.LogInformation("GetUnReadMessageCountAssync success: userId={UserId}, count={Count}", userId, unreadMessageCount);
            return unreadMessageCount;
        }

        public async Task<List<Message>> AddMessageAsync(Guid createdBy, IEnumerable<Guid> userIds, string title, string body, string link, CancellationToken ct = default)
        {
            var recipients = userIds?.Where(id => id != Guid.Empty).Distinct().ToList() ?? new List<Guid>();
            if (recipients.Count == 0)
                throw new KnowException(HttpStatusCode.BadRequest, "没有可接收消息的用户");

            var creator = await _userRepository.GetUserByIdAsync(createdBy, ct: ct)
                ?? throw new KnowException(HttpStatusCode.NotFound, "消息创建人不存在");
            var now = DateTimeOffset.UtcNow;
            var messageList = recipients.Select(userId => new Message
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Title = title,
                Body = body,
                Link = link,
                CreatedBy = createdBy,
                Creator = creator,
                CreatedAt = now,
                ReadAt = null
            }).ToList();

            _logger.LogInformation("AddMessageAsync start: createdBy={CreatedBy}, recipientCount={Count}", createdBy, messageList.Count);
            await _db.Messages.AddRangeAsync(messageList, ct);
            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("AddMessageAsync success: createdBy={CreatedBy}, recipientCount={Count}", createdBy, messageList.Count);
            return messageList;
        }

        public async Task<List<Message>> ModifyMessageReadAsync(Guid userId, IEnumerable<Guid> messageIds, CancellationToken ct = default)
        {
            var ids = messageIds?.Where(id => id != Guid.Empty).Distinct().ToList() ?? new List<Guid>();
            if (ids.Count == 0)
                return new List<Message>();

            // 只允许标记自己的消息，避免通过 id 修改他人消息
            var messages = await _db.Messages
                .Include(i => i.Creator)
                .Where(w => w.UserId.Equals(userId) && ids.Contains(w.Id) && w.ReadAt == null)
                .ToListAsync(ct);

            if (messages.Count == 0)
                return messages;

            var now = DateTimeOffset.UtcNow;
            foreach (var message in messages)
            {
                message.ReadAt = now;
            }

            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("ModifyMessageReadAsync success: userId={UserId}, requested={Requested}, updated={Updated}",
                userId, ids.Count, messages.Count);
            return messages;
        }

        public async Task<List<Message>> ModifyAllMessageReadAsync(Guid userId, CancellationToken ct = default)
        {
            var messages = await _db.Messages
                .Include(i => i.Creator)
                .Where(w => w.UserId.Equals(userId) && w.ReadAt == null)
                .ToListAsync(ct);

            if (messages.Count == 0)
                return messages;

            var now = DateTimeOffset.UtcNow;
            foreach (var message in messages)
            {
                message.ReadAt = now;
            }

            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("ModifyAllMessageReadAsync success: userId={UserId}, updated={Updated}", userId, messages.Count);
            return messages;
        }
    }
}
