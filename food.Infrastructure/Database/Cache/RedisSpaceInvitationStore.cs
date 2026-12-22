using food.Application.Infrastructure.Cache;
using Microsoft.Extensions.Logging;

namespace food.Infrastructure.Database.Cache
{
    /// <summary>空间邀请链接存储：基于通用链接有效期服务实现，scope = space:invite</summary>
    public sealed class RedisSpaceInvitationStore : ISpaceInvitationStore
    {
        private readonly ILinkExpiryService _linkExpiryService;
        private readonly ILogger<RedisSpaceInvitationStore> _logger;

        public RedisSpaceInvitationStore(ILinkExpiryService linkExpiryService, ILogger<RedisSpaceInvitationStore> logger)
        {
            _linkExpiryService = linkExpiryService;
            _logger = logger;
        }

        public async Task SetInvitationAsync(SpaceInvitationPayload invitation, TimeSpan ttl, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            await _linkExpiryService.SetAsync(LinkExpiryScopes.SpaceInvitation, invitation.Link, invitation, ttl, ct);
            _logger.LogInformation("空间邀请写入Redis: spaceId={SpaceId}, inviteeId={InviteeId}, ttl={Ttl}",
                invitation.SpaceId, invitation.InviteeId, ttl);
        }

        public Task<SpaceInvitationPayload?> GetInvitationAsync(string invitationLink, CancellationToken ct = default)
            => _linkExpiryService.GetAsync<SpaceInvitationPayload>(LinkExpiryScopes.SpaceInvitation, invitationLink, ct);

        public Task<SpaceInvitationPayload?> ConsumeInvitationAsync(string invitationLink, CancellationToken ct = default)
            => _linkExpiryService.ConsumeAsync<SpaceInvitationPayload>(LinkExpiryScopes.SpaceInvitation, invitationLink, ct);
    }
}
