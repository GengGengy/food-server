namespace food.Application.Infrastructure.Cache
{
    /// <summary>
    /// 空间邀请在 Redis 中的载荷；Redis key = space:invite:{SHA256(邀请链接)}，有效性由 Redis TTL 控制。
    /// </summary>
    public sealed class SpaceInvitationPayload
    {
        public string Token { get; set; } = string.Empty;

        /// <summary>规范化后的站内邀请链接路径：/invitations/{token}，Redis key 由该链接哈希得到</summary>
        public string Link { get; set; } = string.Empty;

        public Guid SpaceId { get; set; }

        public string SpaceName { get; set; } = string.Empty;

        public string SpaceDescription { get; set; } = string.Empty;

        public Guid InviterId { get; set; }

        public string InviterName { get; set; } = string.Empty;

        public string InviterEmail { get; set; } = string.Empty;

        public Guid InviteeId { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset ExpiresAt { get; set; }
    }

    public interface ISpaceInvitationStore
    {
        /// <summary>按邀请链接哈希写入邀请，ttl 到期后 Redis 自动删除</summary>
        Task SetInvitationAsync(SpaceInvitationPayload invitation, TimeSpan ttl, CancellationToken ct = default);

        /// <summary>传入邀请链接，先哈希为 key 再查询；不存在或已过期返回 null</summary>
        Task<SpaceInvitationPayload?> GetInvitationAsync(string invitationLink, CancellationToken ct = default);

        /// <summary>传入邀请链接，服务端哈希后原子读取并删除（接受/拒绝/失效时消费），不存在或已过期返回 null</summary>
        Task<SpaceInvitationPayload?> ConsumeInvitationAsync(string invitationLink, CancellationToken ct = default);
    }
}
