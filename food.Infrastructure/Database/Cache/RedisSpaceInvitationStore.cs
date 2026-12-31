using food.Application.Infrastructure.Cache;

namespace food.Infrastructure.Database.Cache
{
    /// <summary>空间邀请链接存储：基于通用链接有效期服务实现，scope = space:invite</summary>
    public sealed class RedisSpaceInvitationStore : ISpaceInvitationStore
    {
        private readonly ILinkExpiryService _linkExpiryService;

        public RedisSpaceInvitationStore(ILinkExpiryService linkExpiryService)
        {
            _linkExpiryService = linkExpiryService;
        }

        public Task SetInvitationAsync(SpaceInvitationPayload invitation, TimeSpan ttl, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return _linkExpiryService.SetAsync(LinkExpiryScopes.SpaceInvitation, invitation.Link, invitation, ttl, ct);
        }

        public Task<SpaceInvitationPayload?> GetInvitationAsync(string invitationLink, CancellationToken ct = default)
            => _linkExpiryService.GetAsync<SpaceInvitationPayload>(LinkExpiryScopes.SpaceInvitation, invitationLink, ct);

        public Task<SpaceInvitationPayload?> ConsumeInvitationAsync(string invitationLink, CancellationToken ct = default)
            => _linkExpiryService.ConsumeAsync<SpaceInvitationPayload>(LinkExpiryScopes.SpaceInvitation, invitationLink, ct);
    }
}
