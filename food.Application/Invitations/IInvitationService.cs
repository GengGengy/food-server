using food.Application.Contracts.Requests.Space;
using food.Application.Contracts.Responses.Space;

namespace food.Application.Invitations
{
    public interface IInvitationService
    {
        /// <summary>空间管理者发送邀请（仅写入 Redis 并向被邀请人发送站内消息，不直接加入空间）</summary>
        Task<SpaceInvitationResponse> InviteSpaceMemberAsync(Guid spaceId, InviteSpaceMemberModel model, CancellationToken ct = default);

        /// <summary>传入邀请链接，后端哈希后校验 Redis key 是否存在并返回邀请详情</summary>
        Task<SpaceInvitationResponse> GetInvitationAsync(string link, CancellationToken ct = default);

        /// <summary>传入邀请链接，消费 Redis key、加入空间并通知邀请人</summary>
        Task<SpaceInvitationResultResponse> AcceptInvitationAsync(string link, CancellationToken ct = default);

        /// <summary>传入邀请链接，消费 Redis key 并通知邀请人</summary>
        Task<SpaceInvitationResultResponse> RejectInvitationAsync(string link, CancellationToken ct = default);
    }
}
