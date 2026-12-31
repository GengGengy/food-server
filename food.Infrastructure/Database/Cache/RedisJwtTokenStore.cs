using food.Application.Helper;
using food.Application.Infrastructure.Cache;
using food.Application.Security;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Text.Json;

namespace food.Infrastructure.Database.Cache
{
    /// <summary>
    /// JWT 刷新令牌与废弃会话存储：刷新令牌以 Redis TTL 控制有效期，
    /// 废弃会话标记采用本地内存（L1）+ Redis（L2）两级缓存，减少鉴权中间件对 Redis 的读取。
    /// </summary>
    public sealed class RedisJwtTokenStore : IJwtTokenStore
    {
        private const string SetWithGetScript = @"
local old = redis.call('GET', KEYS[1])
redis.call('SET', KEYS[1], ARGV[1], 'PX', ARGV[2])
return old";

        private const string KeepTtlSetScript = @"
local ttl = redis.call('PTTL', KEYS[1])
if ttl == -2 then
    return 0
elseif ttl == -1 then
    redis.call('SET', KEYS[1], ARGV[1])
    return 1
else
    redis.call('SET', KEYS[1], ARGV[1], 'PX', ttl)
    return 1
end
";

        private readonly IDatabase _db;
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<RedisJwtTokenStore> _logger;

        public RedisJwtTokenStore(
            IConnectionMultiplexer connection,
            IMemoryCache memoryCache,
            ILogger<RedisJwtTokenStore> logger)
        {
            _db = connection.GetDatabase();
            _memoryCache = memoryCache;
            _logger = logger;
        }

        public async Task<RefreshPayload?> ReplaceRefreshPayloadAsync(
            Guid userId, RefreshPayload payload, TimeSpan ttl, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var key = CacheKeyHelper.GetRefreshTokenKey(userId);
            var json = JsonSerializer.Serialize(payload);

            // 查到旧值再写回 Redis，用旧 sessionId 做黑名单
            var oldResult = await _db.ScriptEvaluateAsync(
                SetWithGetScript,
                new RedisKey[] { key },
                new RedisValue[] { json, (long)ttl.TotalMilliseconds });

            return DeserializePayload(oldResult.IsNull ? null : oldResult.ToString(), userId);
        }

        public async Task<RefreshPayload?> GetRefreshPayloadAsync(Guid userId, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var result = await _db.StringGetAsync(CacheKeyHelper.GetRefreshTokenKey(userId));
            return result.HasValue ? DeserializePayload(result.ToString(), userId) : null;
        }

        public async Task<bool> UpdateRefreshPayloadKeepTtlAsync(
            Guid userId, RefreshPayload payload, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var result = await _db.ScriptEvaluateAsync(
                KeepTtlSetScript,
                new RedisKey[] { CacheKeyHelper.GetRefreshTokenKey(userId) },
                new RedisValue[] { JsonSerializer.Serialize(payload) });

            return !result.IsNull && result.ToString() == "1";
        }

        public async Task<bool> DeleteRefreshPayloadAsync(Guid userId, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return await _db.KeyDeleteAsync(CacheKeyHelper.GetRefreshTokenKey(userId));
        }

        public async Task<bool> MarkSessionAbandonedAsync(
            Guid sessionId, string nextSessionId, TimeSpan ttl, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var key = CacheKeyHelper.GetAbandonSessionKey(sessionId);
            return await _db.StringSetAsync(key, nextSessionId, ttl);
        }

        public async Task<bool> IsSessionAbandonedAsync(Guid sessionId, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var key = CacheKeyHelper.GetAbandonSessionKey(sessionId);

            if (!_memoryCache.TryGetValue<string>(key, out var nextSessionId))
            {
                var redisValue = await _db.StringGetAsync(key);
                if (redisValue.HasValue)
                {
                    nextSessionId = redisValue.ToString();
                    var ttl = await _db.KeyTimeToLiveAsync(key);
                    if (ttl.HasValue)
                    {
                        var localTtl = TimeSpan.FromTicks(ttl.Value.Ticks / 2);
                        _memoryCache.Set(key, nextSessionId, localTtl);
                    }
                }
            }

            return !string.IsNullOrEmpty(nextSessionId);
        }

        private RefreshPayload? DeserializePayload(string? json, Guid userId)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
                return JsonSerializer.Deserialize<RefreshPayload>(json);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "解析刷新令牌Redis内容失败: userId={UserId}", userId);
                return null;
            }
        }
    }
}
