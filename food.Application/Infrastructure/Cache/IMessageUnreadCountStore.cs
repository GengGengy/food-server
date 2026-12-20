namespace food.Application.Infrastructure.Cache
{
    /// <summary>
    /// 用户未读消息数量 Redis 缓存：以 userId 为 key，避免顶栏 5 秒轮询频繁查询数据库
    /// </summary>
    public interface IMessageUnreadCountStore
    {
        /// <summary>读取缓存；未命中或缓存不可用返回 null</summary>
        Task<int?> GetUnreadCountAsync(Guid userId, CancellationToken ct = default);

        /// <summary>写入/覆盖未读数量缓存</summary>
        Task SetUnreadCountAsync(Guid userId, int count, CancellationToken ct = default);

        /// <summary>
        /// 缓存存在时原子增减未读数量，返回更新后的值；key 不存在或不可用返回 null
        /// </summary>
        Task<int?> ChangeUnreadCountAsync(Guid userId, int delta, CancellationToken ct = default);

        /// <summary>
        /// 批量将多个已缓存用户的未读数量增加 delta；未缓存的用户忽略（下次查询会回源数据库）
        /// </summary>
        Task IncreaseUnreadCountManyAsync(IEnumerable<Guid> userIds, int delta, CancellationToken ct = default);
    }
}
