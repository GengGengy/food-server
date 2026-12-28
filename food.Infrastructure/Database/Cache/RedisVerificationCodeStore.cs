using food.Application.Helper;
using food.Application.Infrastructure.Cache;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace food.Infrastructure.Database.Cache
{
    /// <summary>邮箱验证码 Redis 存储</summary>
    public sealed class RedisVerificationCodeStore : IVerificationCodeStore
    {
        private readonly IDatabase _db;
        private readonly ILogger<RedisVerificationCodeStore> _logger;

        public RedisVerificationCodeStore(IConnectionMultiplexer connection, ILogger<RedisVerificationCodeStore> logger)
        {
            _db = connection.GetDatabase();
            _logger = logger;
        }

        public async Task SetAsync(string email, string code, TimeSpan ttl, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            _logger.LogInformation("验证码写入Redis: email={Email}, ttl={Ttl}", email, ttl);
            await _db.StringSetAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email), code, ttl);
        }

        public async Task<string?> GetAsync(string email, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var v = await _db.StringGetAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email));
            _logger.LogInformation("验证码读取Redis: email={Email}, found={Found}", email, v.HasValue);
            return v.HasValue ? v.ToString() : null;
        }

        public async Task<string?> GetDeleteAsync(string email, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var v = await _db.StringGetDeleteAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email));
            _logger.LogInformation("验证码读取Redis: email={Email}, found={Found}", email, v.HasValue);
            return v.HasValue ? v.ToString() : null;
        }

        public async Task RemoveAsync(string email, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            await _db.KeyDeleteAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email));
            _logger.LogInformation("验证码删除Redis: email={Email}", email);
        }

        public async Task<TimeSpan?> GetRemainingTtlAsync(string email, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var ttl = await _db.KeyTimeToLiveAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email));
            _logger.LogInformation("验证码TTL查询: email={Email}, ttl={Ttl}", email, ttl);
            return ttl;
        }
    }
}
