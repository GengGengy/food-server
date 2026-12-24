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
            => await _invitationService.InviteSpaceMemberAsync(spaceId, inviteSpaceMemberModel, ct);

        [HttpPost("invitations/validate")]
        public async Task<SpaceInvitationResponse> ValidateInvitationAsync([FromBody] InvitationLinkModel model, CancellationToken ct)
            => await _invitationService.GetInvitationAsync(model.Link, ct);

        [HttpPost("invitations/accept")]
        public async Task<SpaceInvitationResultResponse> AcceptInvitationAsync([FromBody] InvitationLinkModel model, CancellationToken ct)
            => await _invitationService.AcceptInvitationAsync(model.Link, ct);

        [HttpPost("invitations/reject")]
        public async Task<SpaceInvitationResultResponse> RejectInvitationAsync([FromBody] InvitationLinkModel model, CancellationToken ct)
            => await _invitationService.RejectInvitationAsync(model.Link, ct);
    }
}
