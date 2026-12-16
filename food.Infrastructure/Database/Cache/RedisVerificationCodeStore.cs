using food.Application.Helper;
using food.Application.Infrastructure.Cache;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Cache
{
    public sealed class RedisVerificationCodeStore : IVerificationCodeStore
    {
        private readonly IDatabase _db;

        public RedisVerificationCodeStore(IConnectionMultiplexer connection)
        {
            _db = connection.GetDatabase();
        }

        public Task SetAsync(string email, string code, TimeSpan ttl, CancellationToken ct = default)
            => _db.StringSetAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email), code, ttl);

        public async Task<string?> GetAsync(string email, CancellationToken ct = default)
        {
            var v = await _db.StringGetAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email));
            return v.HasValue ? v.ToString() : null;
        }

        public Task RemoveAsync(string email, CancellationToken ct = default)
            => _db.KeyDeleteAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email));

        public async Task<TimeSpan?> GetRemainingTtlAsync(string email, CancellationToken ct = default)
        {
            var ttl = await _db.KeyTimeToLiveAsync(CacheKeyHelper.GetVerifyEmailCodeKey(email));
            return ttl;
        }
    }
}
