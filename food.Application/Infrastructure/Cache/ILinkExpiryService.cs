namespace food.Application.Infrastructure.Cache
{
    /// <summary>
    /// 链接有效期作用域（Redis key 前缀），隔离不同业务的链接：
    /// 同一链接在不同作用域下互不影响。
    /// </summary>
    public static class LinkExpiryScopes
    {
        /// <summary>空间邀请链接</summary>
        public const string SpaceInvitation = "space:invite";

        /// <summary>站内消息跳转链接</summary>
        public const string MessageLink = "message:link";
    }

    /// <summary>链接有效期状态</summary>
    public sealed class ExpiringLinkState
    {
        /// <summary>规范化后的链接</summary>
        public string Link { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset ExpiresAt { get; set; }

        /// <summary>剩余有效期；已过期时小于等于 0</summary>
        public TimeSpan RemainingTtl { get; set; }

        public bool IsExpired => RemainingTtl <= TimeSpan.Zero;
    }

    /// <summary>
    /// 通用链接有效期封装：按「作用域 + 链接」记录 TTL 与业务载荷。
    /// 可用于邀请链接、消息跳转链接等需要过期失效的场景。
    /// </summary>
    public interface ILinkExpiryService
    {
        /// <summary>
        /// 写入/覆盖链接有效期及载荷；返回到期时间。
        /// link 支持站内路径或完整 http(s) 链接；过期后逻辑上立即失效。
        /// </summary>
        Task<DateTimeOffset> SetAsync<T>(string scope, string link, T payload, TimeSpan ttl, CancellationToken ct = default)
            where T : class;

        /// <summary>
        /// 只登记链接有效期，不保存业务载荷；返回到期时间。
        /// </summary>
        Task<DateTimeOffset> SetAsync(string scope, string link, TimeSpan ttl, CancellationToken ct = default);

        /// <summary>读取未过期的载荷；不存在或已过期返回 null</summary>
        Task<T?> GetAsync<T>(string scope, string link, CancellationToken ct = default)
            where T : class;

        /// <summary>查询链接状态（包含已过期后的保留期）；不存在返回 null</summary>
        Task<ExpiringLinkState?> GetStateAsync(string scope, string link, CancellationToken ct = default);

        /// <summary>判断链接当前是否仍有效</summary>
        Task<bool> IsValidAsync(string scope, string link, CancellationToken ct = default);

        /// <summary>读取剩余有效期；不存在或已过期返回 null</summary>
        Task<TimeSpan?> GetRemainingTtlAsync(string scope, string link, CancellationToken ct = default);

        /// <summary>原子读取并删除链接（一次性消费），返回未过期的载荷；不存在或已过期返回 null</summary>
        Task<T?> ConsumeAsync<T>(string scope, string link, CancellationToken ct = default)
            where T : class;

        /// <summary>立即移除链接；返回是否实际删除</summary>
        Task<bool> RemoveAsync(string scope, string link, CancellationToken ct = default);
    }
}
