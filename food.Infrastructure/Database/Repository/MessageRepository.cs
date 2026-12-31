using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace food.Infrastructure.Database.Repository
{
    public sealed class MessageRepository : IMessageRepository
    {
        private readonly AppDbContext _db;

        public MessageRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Message>> GetMessageListByLastIdAsync(int pageSize, Guid userId, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isRead = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
                throw new ArgumentException($"pageSize is null, pageSize：{pageSize}", nameof(pageSize));

            if (lastCreateTime.HasValue != lastId.HasValue)
            {
                lastCreateTime = null;
                lastId = null;
            }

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

            return await query
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Take(pageSize)
                .ToListAsync(ct);
        }

        public async Task<int> GetUnReadMessageCountAssync(Guid userId, CancellationToken ct = default)
        {
            return await _db.Messages.CountAsync(c => c.UserId.Equals(userId) && c.ReadAt == null, ct);
        }

        public async Task<List<Message>> AddMessageAsync(Guid createdBy, IEnumerable<Guid> userIds, string title, string body, string link, CancellationToken ct = default)
        {
            var recipients = (userIds ?? Enumerable.Empty<Guid>())
                .Where(id => id != Guid.Empty)
                .Distinct()
                .ToList();
            var now = DateTimeOffset.UtcNow;
            var messageList = recipients.Select(userId => new Message
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Title = title,
                Body = body,
                Link = link,
                CreatedBy = createdBy,
                CreatedAt = now,
                ReadAt = null
            }).ToList();

            if (messageList.Count > 0)
            {
                await _db.Messages.AddRangeAsync(messageList, ct);
                await _db.SaveChangesAsync(ct);
            }

            return messageList;
        }

        public async Task<List<Message>> ModifyMessageReadAsync(Guid userId, IEnumerable<Guid> messageIds, CancellationToken ct = default)
        {
            var ids = (messageIds ?? Enumerable.Empty<Guid>())
                .Where(id => id != Guid.Empty)
                .Distinct()
                .ToList();

            // 只允许标记自己的消息，避免通过 id 修改他人消息
            var messages = await _db.Messages
                .Include(i => i.Creator)
                .AsNoTracking()
                .Where(w => w.UserId.Equals(userId) && ids.Contains(w.Id) && w.ReadAt == null)
                .ToListAsync(ct);

            if (messages.Count == 0)
                return messages;

            var now = DateTimeOffset.UtcNow;
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await _db.Messages
                    .Where(w => w.UserId.Equals(userId) && ids.Contains(w.Id) && w.ReadAt == null)
                    .ExecuteUpdateAsync(e => e.SetProperty(p => p.ReadAt, p => now), ct);
            });

            foreach (var message in messages)
                message.ReadAt = now;

            return messages;
        }

        public async Task<List<Message>> ModifyAllMessageReadAsync(Guid userId, CancellationToken ct = default)
        {
            var messages = await _db.Messages
                .Include(i => i.Creator)
                .AsNoTracking()
                .Where(w => w.UserId.Equals(userId) && w.ReadAt == null)
                .ToListAsync(ct);

            if (messages.Count == 0)
                return messages;

            var now = DateTimeOffset.UtcNow;
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await _db.Messages
                    .Where(w => w.UserId.Equals(userId) && w.ReadAt == null)
                    .ExecuteUpdateAsync(e => e.SetProperty(p => p.ReadAt, p => now), ct);
            });

            foreach (var message in messages)
                message.ReadAt = now;

            return messages;
        }
    }
}
