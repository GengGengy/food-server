using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Infrastructure.Cache
{
    public interface IVerificationCodeStore
    {
        /// <summary>写入验证码，ttl 后过期</summary>
        Task SetAsync(string email, string code, TimeSpan ttl, CancellationToken ct = default);

        /// <summary>读取验证码，不存在返回 null</summary>
        Task<string?> GetAsync(string email, CancellationToken ct = default);

        /// <summary>删除验证码</summary>
        Task RemoveAsync(string email, CancellationToken ct = default);

        /// <summary>查询剩余有效期；key 不存在返回 null</summary>
        Task<TimeSpan?> GetRemainingTtlAsync(string email, CancellationToken ct = default);
    }
}
