using food.Api.Filters;
using food.Application.Contracts.Requests.Space;
using food.Application.Contracts.Responses.Space;
using food.Application.Invitations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace food.Api.Controllers
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class InvitationController : ControllerBase
    {
        private readonly ILogger<InvitationController> _logger;
        private readonly IInvitationService _invitationService;

        public InvitationController(ILogger<InvitationController> logger, IInvitationService invitationService)
        {
            _logger = logger;
            _invitationService = invitationService;
        }

        [HttpPost("spaces/{spaceId}/invitations")]
        [SpaceManagerAuthorize]
        public async Task<SpaceInvitationResponse> InviteSpaceMemberAsync([FromRoute] Guid spaceId,
            [FromBody] InviteSpaceMemberModel inviteSpaceMemberModel, CancellationToken ct)
        {
            _logger.LogInformation("HTTP POST /api/spaces/{SpaceId}/invitations userId={UserId}, expireMinutes={ExpireMinutes}",
                spaceId, inviteSpaceMemberModel.UserId, inviteSpaceMemberModel.ExpireMinutes);
            return await _invitationService.InviteSpaceMemberAsync(spaceId, inviteSpaceMemberModel, ct);
        }

        /// <summary>前端传入邀请链接（站内路径或完整 URL），后端哈希后检查 Redis 是否存在</summary>
        [HttpPost("invitations/validate")]
        public async Task<SpaceInvitationResponse> ValidateInvitationAsync([FromBody] InvitationLinkModel model, CancellationToken ct)
        {
            _logger.LogInformation("HTTP POST /api/invitations/validate link={Link}", model.Link);
            return await _invitationService.GetInvitationAsync(model.Link, ct);
        }

        [HttpPost("invitations/accept")]
        public async Task<SpaceInvitationResultResponse> AcceptInvitationAsync([FromBody] InvitationLinkModel model, CancellationToken ct)
        {
            _logger.LogInformation("HTTP POST /api/invitations/accept link={Link}", model.Link);
            return await _invitationService.AcceptInvitationAsync(model.Link, ct);
        }

        [HttpPost("invitations/reject")]
        public async Task<SpaceInvitationResultResponse> RejectInvitationAsync([FromBody] InvitationLinkModel model, CancellationToken ct)
        {
            _logger.LogInformation("HTTP POST /api/invitations/reject link={Link}", model.Link);
            return await _invitationService.RejectInvitationAsync(model.Link, ct);
        }
    }
}
