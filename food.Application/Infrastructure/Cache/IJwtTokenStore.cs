using food.Application.Security;

namespace food.Application.Infrastructure.Cache
{
    /// <summary>
    /// JWT 刷新令牌与废弃会话的缓存存储（Redis + 本地内存两级缓存）。
    /// </summary>
    public interface IJwtTokenStore
    {
        /// <summary>
        /// 原子写入/覆盖指定用户的刷新令牌载荷（保持原 TTL 重置为 ttl），返回被覆盖前的旧载荷。
        /// </summary>
        Task<RefreshPayload?> ReplaceRefreshPayloadAsync(Guid userId, RefreshPayload payload, TimeSpan ttl, CancellationToken ct = default);

        /// <summary>读取指定用户的刷新令牌载荷；不存在返回 null</summary>
        Task<RefreshPayload?> GetRefreshPayloadAsync(Guid userId, CancellationToken ct = default);

        /// <summary>保留原 TTL 更新刷新令牌载荷；key 不存在时不写入，返回是否更新成功</summary>
        Task<bool> UpdateRefreshPayloadKeepTtlAsync(Guid userId, RefreshPayload payload, CancellationToken ct = default);

        /// <summary>删除指定用户的刷新令牌载荷，返回是否实际删除</summary>
        Task<bool> DeleteRefreshPayloadAsync(Guid userId, CancellationToken ct = default);

        /// <summary>标记会话已废弃（值通常为接替它的新 sessionId），ttl 到期自动清除</summary>
        Task<bool> MarkSessionAbandonedAsync(Guid sessionId, string nextSessionId, TimeSpan ttl, CancellationToken ct = default);

        /// <summary>
        /// 判断会话是否已废弃：优先读本地内存缓存，未命中回源 Redis 并按剩余 TTL 的一半缓存。
        /// </summary>
        Task<bool> IsSessionAbandonedAsync(Guid sessionId, CancellationToken ct = default);
    }
}
