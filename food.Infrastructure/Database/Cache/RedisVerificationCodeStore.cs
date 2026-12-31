using food.Application.Helper;
using food.Application.Infrastructure.Cache;
using StackExchange.Redis;

namespace food.Infrastructure.Database.Cache
{
    /// <summary>邮箱验证码 Redis 存储</summary>
    public sealed class RedisVerificationCodeStore : IVerificationCodeStore
    {
        private readonly IDatabase _db;

        public RedisVerificationCodeStore(IConnectionMultiplexer connection)
        {
            _db = connection.GetDatabase();
        }

        public async Task SetAsync(string email, string code, TimeSpan ttl, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            await _db.StringSetAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email), code, ttl);
        }

        public async Task<string?> GetAsync(string email, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var v = await _db.StringGetAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email));
            return v.HasValue ? v.ToString() : null;
        }

        public async Task<string?> GetDeleteAsync(string email, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var v = await _db.StringGetDeleteAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email));
            return v.HasValue ? v.ToString() : null;
        }

        public async Task RemoveAsync(string email, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            await _db.KeyDeleteAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email));
        }

        public async Task<TimeSpan?> GetRemainingTtlAsync(string email, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return await _db.KeyTimeToLiveAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email));
        }
    }
}
