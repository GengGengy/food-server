using food.Application.Helper;
using food.Application.Infrastructure.Cache;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace food.Infrastructure.Database.Cache
{
    /// <summary>用户未读消息数量 Redis 缓存</summary>
    public sealed class RedisMessageUnreadCountStore : IMessageUnreadCountStore
    {
        private readonly IDatabase _db;
        private readonly ILogger<RedisMessageUnreadCountStore> _logger;

        private static readonly TimeSpan UnreadCountTtl = TimeSpan.FromDays(1);

        private const string ChangeUnreadIfExistsScript = @"
local v = redis.call('GET', KEYS[1])
if not v then return -1 end
local n = tonumber(v)
if not n then return -1 end
local newVal = redis.call('INCRBY', KEYS[1], ARGV[1])
if newVal < 0 then
    redis.call('SET', KEYS[1], '0', 'PX', ARGV[2])
    return 0
end
if redis.call('PTTL', KEYS[1]) < 0 then
    redis.call('PEXPIRE', KEYS[1], ARGV[2])
end
return newVal
";

        public RedisMessageUnreadCountStore(IConnectionMultiplexer connection, ILogger<RedisMessageUnreadCountStore> logger)
        {
            _db = connection.GetDatabase();
            _logger = logger;
        }

        public async Task<int?> GetUnreadCountAsync(Guid userId, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var value = await _db.StringGetAsync(CacheKeyHelper.GetUnreadMessageCountKey(userId));
                if (!value.HasValue)
                    return null;

                if (!int.TryParse(value.ToString(), out var count) || count < 0)
                {
                    _logger.LogWarning("未读消息缓存值异常，忽略缓存: userId={UserId}, value={Value}", userId, value.ToString());
                    return null;
                }

                _logger.LogInformation("未读消息缓存命中: userId={UserId}, count={Count}", userId, count);
                return count;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "未读消息缓存读取失败，回退数据库: userId={UserId}", userId);
                return null;
            }
        }

        public async Task SetUnreadCountAsync(Guid userId, int count, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var safeCount = Math.Max(0, count);
            try
            {
                await _db.StringSetAsync(CacheKeyHelper.GetUnreadMessageCountKey(userId), safeCount, UnreadCountTtl);
                _logger.LogInformation("未读消息缓存写入: userId={UserId}, count={Count}", userId, safeCount);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "未读消息缓存写入失败: userId={UserId}", userId);
            }
        }

        public async Task<int?> ChangeUnreadCountAsync(Guid userId, int delta, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            if (delta == 0)
                return await GetUnreadCountAsync(userId, ct);

            try
            {
                var result = await _db.ScriptEvaluateAsync(
                    ChangeUnreadIfExistsScript,
                    new RedisKey[] { CacheKeyHelper.GetUnreadMessageCountKey(userId) },
                    new RedisValue[] { delta, (long)UnreadCountTtl.TotalMilliseconds });

                if (result.IsNull || !long.TryParse(result.ToString(), out var newValue) || newValue < 0)
                {
                    _logger.LogInformation("未读消息缓存不存在或不合法，跳过增量更新: userId={UserId}, delta={Delta}", userId, delta);
                    return null;
                }

                var count = (int)Math.Min(int.MaxValue, newValue);
                _logger.LogInformation("未读消息缓存更新: userId={UserId}, delta={Delta}, count={Count}", userId, delta, count);
                return count;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "未读消息缓存更新失败: userId={UserId}, delta={Delta}", userId, delta);
                return null;
            }
        }

        public async Task IncreaseUnreadCountManyAsync(IEnumerable<Guid> userIds, int delta, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            if (delta == 0)
                return;

            var ids = userIds?.Where(id => id != Guid.Empty).Distinct().ToList() ?? new List<Guid>();
            if (ids.Count == 0)
                return;

            try
            {
                var batch = _db.CreateBatch();
                var tasks = ids.Select(userId => batch.ScriptEvaluateAsync(
                    ChangeUnreadIfExistsScript,
                    new RedisKey[] { CacheKeyHelper.GetUnreadMessageCountKey(userId) },
                    new RedisValue[] { delta, (long)UnreadCountTtl.TotalMilliseconds })).ToList();
                batch.Execute();
                await Task.WhenAll(tasks);

                _logger.LogInformation("未读消息缓存批量增加完成: userCount={UserCount}, delta={Delta}", ids.Count, delta);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "未读消息缓存批量增加失败: userCount={UserCount}, delta={Delta}", ids.Count, delta);
            }
        }
    }
}
