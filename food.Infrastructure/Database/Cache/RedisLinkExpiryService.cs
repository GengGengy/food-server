using food.Application.Helper;
using food.Application.Infrastructure.Cache;
using food.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Net;
using System.Text.Json;

namespace food.Infrastructure.Database.Cache
{
    /// <summary>
    /// Redis 通用链接有效期实现：key = {scope}:{SHA256(规范化链接)}，
    /// 逻辑过期时间保存在记录中，Redis 物理 TTL 额外保留一段清理缓冲，便于过期后查询状态。
    /// </summary>
    public sealed class RedisLinkExpiryService : ILinkExpiryService
    {
        /// <summary>过期后记录在 Redis 中继续保留的时长，便于查询「已过期」状态</summary>
        private static readonly TimeSpan ExpiredRetention = TimeSpan.FromDays(90);

        private const string ConsumeLinkScript = @"
local v = redis.call('GET', KEYS[1])
if v then
    redis.call('DEL', KEYS[1])
end
return v
";

        private readonly IDatabase _db;
        private readonly ILogger<RedisLinkExpiryService> _logger;

        public RedisLinkExpiryService(IConnectionMultiplexer connection, ILogger<RedisLinkExpiryService> logger)
        {
            _db = connection.GetDatabase();
            _logger = logger;
        }

        private sealed class LinkEntry
        {
            public string Link { get; set; } = string.Empty;
            public string? PayloadJson { get; set; }
            public DateTimeOffset CreatedAt { get; set; }
            public DateTimeOffset ExpiresAt { get; set; }
        }

        public Task<DateTimeOffset> SetAsync(string scope, string link, TimeSpan ttl, CancellationToken ct = default)
            => SetInternalAsync(scope, link, null, ttl, ct);

        public Task<DateTimeOffset> SetAsync<T>(string scope, string link, T payload, TimeSpan ttl, CancellationToken ct = default)
            where T : class
        {
            if (payload is null)
                throw new KnowException(HttpStatusCode.BadRequest, "链接载荷不能为空");
            return SetInternalAsync(scope, link, JsonSerializer.Serialize(payload), ttl, ct);
        }

        private async Task<DateTimeOffset> SetInternalAsync(string scope, string link, string? payloadJson, TimeSpan ttl, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (ttl <= TimeSpan.Zero)
                throw new KnowException(HttpStatusCode.BadRequest, "链接有效期必须大于 0");

            var normalizedLink = NormalizeLink(link);
            var key = GetKey(scope, normalizedLink);
            var now = DateTimeOffset.UtcNow;
            var entry = new LinkEntry
            {
                Link = normalizedLink,
                PayloadJson = payloadJson,
                CreatedAt = now,
                ExpiresAt = now.Add(ttl),
            };

            var physicalTtl = ttl + ExpiredRetention;
            await _db.StringSetAsync(key, JsonSerializer.Serialize(entry), physicalTtl);
            _logger.LogInformation("链接有效期写入Redis: scope={Scope}, link={Link}, ttl={Ttl}, expiresAt={ExpiresAt}",
                NormalizeScope(scope), normalizedLink, ttl, entry.ExpiresAt);
            return entry.ExpiresAt;
        }

        public async Task<T?> GetAsync<T>(string scope, string link, CancellationToken ct = default)
            where T : class
        {
            ct.ThrowIfCancellationRequested();
            var entry = await GetEntryAsync(scope, link, ct);
            if (entry is null || entry.ExpiresAt <= DateTimeOffset.UtcNow)
                return null;
            return DeserializePayload<T>(entry, scope, link);
        }

        public async Task<ExpiringLinkState?> GetStateAsync(string scope, string link, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var entry = await GetEntryAsync(scope, link, ct);
            if (entry is null)
                return null;

            return new ExpiringLinkState
            {
                Link = entry.Link,
                CreatedAt = entry.CreatedAt,
                ExpiresAt = entry.ExpiresAt,
                RemainingTtl = entry.ExpiresAt - DateTimeOffset.UtcNow,
            };
        }

        public async Task<bool> IsValidAsync(string scope, string link, CancellationToken ct = default)
        {
            var state = await GetStateAsync(scope, link, ct);
            return state is not null && !state.IsExpired;
        }

        public async Task<TimeSpan?> GetRemainingTtlAsync(string scope, string link, CancellationToken ct = default)
        {
            var state = await GetStateAsync(scope, link, ct);
            return state is not null && !state.IsExpired ? state.RemainingTtl : null;
        }

        public async Task<T?> ConsumeAsync<T>(string scope, string link, CancellationToken ct = default)
            where T : class
        {
            ct.ThrowIfCancellationRequested();
            var normalizedLink = NormalizeLink(link);
            var key = GetKey(scope, normalizedLink);
            var result = await _db.ScriptEvaluateAsync(ConsumeLinkScript, new RedisKey[] { key });
            if (result.IsNull)
                return null;

            var entry = DeserializeEntry(result.ToString(), scope, normalizedLink);
            if (entry is null || entry.ExpiresAt <= DateTimeOffset.UtcNow)
                return null;
            return DeserializePayload<T>(entry, scope, normalizedLink);
        }

        public async Task<bool> RemoveAsync(string scope, string link, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var normalizedLink = NormalizeLink(link);
            var key = GetKey(scope, normalizedLink);
            var removed = await _db.KeyDeleteAsync(key);
            if (removed)
                _logger.LogInformation("链接有效期移除Redis: scope={Scope}, link={Link}", NormalizeScope(scope), normalizedLink);
            return removed;
        }

        private async Task<LinkEntry?> GetEntryAsync(string scope, string link, CancellationToken ct)
        {
            var normalizedLink = NormalizeLink(link);
            var key = GetKey(scope, normalizedLink);
            var value = await _db.StringGetAsync(key);
            if (!value.HasValue)
                return null;
            return DeserializeEntry(value.ToString(), scope, normalizedLink);
        }

        private LinkEntry? DeserializeEntry(string? json, string scope, string link)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;
            try
            {
                return JsonSerializer.Deserialize<LinkEntry>(json);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "解析链接有效期Redis内容失败: scope={Scope}, link={Link}", NormalizeScope(scope), link);
                return null;
            }
        }

        private T? DeserializePayload<T>(LinkEntry entry, string scope, string link) where T : class
        {
            if (string.IsNullOrWhiteSpace(entry.PayloadJson))
                return null;
            try
            {
                return JsonSerializer.Deserialize<T>(entry.PayloadJson);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "解析链接载荷失败: scope={Scope}, link={Link}", NormalizeScope(scope), link);
                return null;
            }
        }

        private static string GetKey(string scope, string normalizedLink)
            => CacheKeyHelper.GetExpiringLinkKey(NormalizeScope(scope), normalizedLink);

        private static string NormalizeScope(string? scope)
        {
            var value = (scope ?? string.Empty).Trim().TrimEnd(':');
            if (value.Length == 0 || value.Length > 64 ||
                value.Any(c => !(char.IsLetterOrDigit(c) || c == ':' || c == '_' || c == '-')))
            {
                throw new KnowException(HttpStatusCode.BadRequest, "链接有效期作用域格式不正确");
            }
            return value;
        }

        /// <summary>规范化链接：支持站内路径与完整 http(s) 链接，保证同一链接生成相同 key</summary>
        private static string NormalizeLink(string? link)
        {
            var raw = (link ?? string.Empty).Trim();
            if (raw.Length == 0)
                throw new KnowException(HttpStatusCode.BadRequest, "链接不能为空");

            if (Uri.TryCreate(raw, UriKind.Absolute, out var absolute))
            {
                if (absolute.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) ||
                    absolute.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                    return absolute.AbsoluteUri;
                // 部分平台会把 /xxx 解析成 file://，此类继续按站内路径处理；其他协议直接拒绝
                if (!absolute.Scheme.Equals(Uri.UriSchemeFile, StringComparison.OrdinalIgnoreCase))
                    throw new KnowException(HttpStatusCode.BadRequest, "链接仅支持站内路径或 http(s) 链接");
            }

            if (raw.StartsWith("//", StringComparison.Ordinal))
                throw new KnowException(HttpStatusCode.BadRequest, "链接仅支持站内路径或 http(s) 链接");

            if (!raw.StartsWith('/'))
                raw = "/" + raw;
            return raw;
        }
    }
}
