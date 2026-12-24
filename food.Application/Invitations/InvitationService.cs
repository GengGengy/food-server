using food.Application.Contracts.Requests.Space;
using food.Application.Contracts.Responses.Space;
using food.Application.Infrastructure;
using food.Application.Infrastructure.Cache;
using food.Application.Infrastructure.Repository;
using food.Application.Messages;
using food.Domain.Entities;
using food.Domain.Enum;
using food.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Security.Cryptography;

namespace food.Application.Invitations
{
    //TODO 优化代码、sql、日志

    public sealed class InvitationService : IInvitationService
    {
        private const int DefaultExpireMinutes = 1440;
        private const int MaxExpireMinutes = 43200;
        private const string InvitationPathPrefix = "/invitations/";

        private readonly ILogger<InvitationService> _logger;
        private readonly ICurrentUser _currentUser;
        private readonly ISpaceInvitationStore _invitationStore;
        private readonly ISpaceRepository _spaceRepository;
        private readonly ISpaceMemberRepository _spaceMemberRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMessageService _messageService;

        public InvitationService(
            ILogger<InvitationService> logger,
            ICurrentUser currentUser,
            ISpaceInvitationStore invitationStore,
            ISpaceRepository spaceRepository,
            ISpaceMemberRepository spaceMemberRepository,
            IUserRepository userRepository,
            IMessageService messageService)
        {
            _logger = logger;
            _currentUser = currentUser;
            _invitationStore = invitationStore;
            _spaceRepository = spaceRepository;
            _spaceMemberRepository = spaceMemberRepository;
            _userRepository = userRepository;
            _messageService = messageService;
        }

        public async Task<SpaceInvitationResponse> InviteSpaceMemberAsync(Guid spaceId, InviteSpaceMemberModel model, CancellationToken ct = default)
        {
            var inviterId = _currentUser.Current().UserId;
            if (model.UserId == Guid.Empty)
                throw new KnowException(HttpStatusCode.BadRequest, "请选择要邀请的用户");
            if (model.UserId == inviterId)
                throw new KnowException(HttpStatusCode.BadRequest, "不能邀请自己");

            var expireMinutes = model.ExpireMinutes <= 0 ? DefaultExpireMinutes : model.ExpireMinutes;
            if (expireMinutes > MaxExpireMinutes)
                throw new KnowException(HttpStatusCode.BadRequest, "邀请有效期最多为 30 天");

            _logger.LogInformation("InviteSpaceMemberAsync start: spaceId={SpaceId}, inviterId={InviterId}, inviteeId={InviteeId}, expireMinutes={ExpireMinutes}",
                spaceId, inviterId, model.UserId, expireMinutes);

            var space = await _spaceRepository.GetSpaceByIdAsync(spaceId, ct);
            if (space is null || space.DeletedAt is not null)
                throw new KnowException(HttpStatusCode.NotFound, "空间不存在或已删除");

            User invitee;
            try
            {
                invitee = await _userRepository.GetUserById(model.UserId, ct);
            }
            catch (KnowException)
            {
                throw new KnowException(HttpStatusCode.NotFound, "被邀请用户不存在");
            }
            if (invitee.DeletedAt is not null)
                throw new KnowException(HttpStatusCode.BadRequest, "被邀请用户不存在或已停用");

            var existingRole = await _spaceMemberRepository.GetSpaceMemberRoleBySpaceIdAndUserId(spaceId, invitee.Id, ct);
            if (existingRole != UserRole.UnKnown)
                throw new KnowException(HttpStatusCode.Conflict, "该用户已经是空间成员");

            var inviter = await _userRepository.GetUserById(inviterId, ct);
            var inviterName = string.IsNullOrWhiteSpace(inviter.DisplayName) ? inviter.EmailLower : inviter.DisplayName;
            var token = GenerateToken();
            var link = $"{InvitationPathPrefix}{token}";
            var now = DateTimeOffset.UtcNow;
            var expiresAt = now.AddMinutes(expireMinutes);
            var payload = new SpaceInvitationPayload
            {
                Token = token,
                Link = link,
                SpaceId = space.Id,
                SpaceName = space.Name,
                SpaceDescription = space.Description ?? string.Empty,
                InviterId = inviterId,
                InviterName = inviterName,
                InviterEmail = inviter.EmailLower,
                InviteeId = invitee.Id,
                CreatedAt = now,
                ExpiresAt = expiresAt,
            };

            try
            {
                // Redis key = space:invite:{SHA256(link)}，TTL 到期自动删除
                await _invitationStore.SetInvitationAsync(payload, TimeSpan.FromMinutes(expireMinutes), ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "InviteSpaceMemberAsync save redis failed: spaceId={SpaceId}, inviteeId={InviteeId}", spaceId, invitee.Id);
                throw new KnowException(HttpStatusCode.InternalServerError, "邀请链接创建失败，请稍后重试");
            }

            var title = $"空间邀请：{inviterName} 邀请你加入「{space.Name}」";
            var body = $"{inviterName} 邀请你加入空间「{space.Name}」。请点击消息查看邀请并选择接受或拒绝，邀请有效期至 {expiresAt.ToLocalTime():yyyy-MM-dd HH:mm}。";

            try
            {
                await _messageService.SendSystemMessageAsync(inviterId, new[] { invitee.Id }, title, body, link, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "InviteSpaceMemberAsync send message failed: spaceId={SpaceId}, inviteeId={InviteeId}", spaceId, invitee.Id);
                await RemoveInvitationQuietlyAsync(link, ct);
                throw new KnowException(HttpStatusCode.InternalServerError, "发送邀请通知失败，请稍后重试");
            }

            _logger.LogInformation("InviteSpaceMemberAsync success: spaceId={SpaceId}, inviteeId={InviteeId}, expiresAt={ExpiresAt}",
                spaceId, invitee.Id, expiresAt);
            return ToResponse(payload);
        }

        public async Task<SpaceInvitationResponse> GetInvitationAsync(string link, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var (_, payload) = await GetValidInvitationAsync(link, currentUserId, ct);
            return ToResponse(payload);
        }

        public async Task<SpaceInvitationResultResponse> AcceptInvitationAsync(string link, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var (normalizedLink, _) = await GetValidInvitationAsync(link, currentUserId, ct);

            var consumed = await ConsumeInvitationAsync(normalizedLink, ct);
            if (consumed is null)
                throw new KnowException(HttpStatusCode.Gone, "邀请链接已过期或已失效");

            _logger.LogInformation("AcceptInvitationAsync start: spaceId={SpaceId}, inviteeId={InviteeId}", consumed.SpaceId, currentUserId);

            var existingRole = await _spaceMemberRepository.GetSpaceMemberRoleBySpaceIdAndUserId(consumed.SpaceId, currentUserId, ct);
            if (existingRole == UserRole.UnKnown)
            {
                try
                {
                    await _spaceMemberRepository.AddSpaceMemberAsync(consumed.SpaceId, currentUserId, UserRole.MEMBER, ct);
                }
                catch (KnowException ex) when (ex.HttpStatus == (int)HttpStatusCode.Conflict)
                {
                    // 并发或同用户多条邀请：已经有成员关系时按接受成功处理
                    _logger.LogWarning("AcceptInvitationAsync already member: spaceId={SpaceId}, userId={UserId}", consumed.SpaceId, currentUserId);
                }
            }

            var inviteeName = await GetUserNameAsync(currentUserId, ct);
            await TrySendNoticeAsync(
                currentUserId,
                consumed.InviterId,
                "空间邀请已接受",
                $"{inviteeName} 已接受邀请，加入空间「{consumed.SpaceName}」。",
                $"/spaces/{consumed.SpaceId}/members",
                ct);

            _logger.LogInformation("AcceptInvitationAsync success: spaceId={SpaceId}, inviteeId={InviteeId}", consumed.SpaceId, currentUserId);
            return new SpaceInvitationResultResponse
            {
                SpaceId = consumed.SpaceId,
                SpaceName = consumed.SpaceName,
                Status = "ACCEPTED",
            };
        }

        public async Task<SpaceInvitationResultResponse> RejectInvitationAsync(string link, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            var (normalizedLink, _) = await GetValidInvitationAsync(link, currentUserId, ct);

            var consumed = await ConsumeInvitationAsync(normalizedLink, ct);
            if (consumed is null)
                throw new KnowException(HttpStatusCode.Gone, "邀请链接已过期或已失效");

            var inviteeName = await GetUserNameAsync(currentUserId, ct);
            await TrySendNoticeAsync(
                currentUserId,
                consumed.InviterId,
                "空间邀请已拒绝",
                $"{inviteeName} 拒绝了加入空间「{consumed.SpaceName}」的邀请。",
                $"/spaces/{consumed.SpaceId}/members",
                ct);

            _logger.LogInformation("RejectInvitationAsync success: spaceId={SpaceId}, inviteeId={InviteeId}", consumed.SpaceId, currentUserId);
            return new SpaceInvitationResultResponse
            {
                SpaceId = consumed.SpaceId,
                SpaceName = consumed.SpaceName,
                Status = "REJECTED",
            };
        }

        /// <summary>
        /// 规范化邀请链接并校验 Redis：支持站内路径 /invitations/{token} 与完整 http(s) 链接，
        /// 后端统一转为站内路径后按 SHA-256 哈希去查 Redis；不存在（过期/已消费）返回 410。
        /// </summary>
        private async Task<(string normalizedLink, SpaceInvitationPayload payload)> GetValidInvitationAsync(string link, Guid currentUserId, CancellationToken ct)
        {
            var normalizedLink = NormalizeInvitationLink(link);

            SpaceInvitationPayload? payload;
            try
            {
                payload = await _invitationStore.GetInvitationAsync(normalizedLink, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetValidInvitationAsync read redis failed");
                throw new KnowException(HttpStatusCode.InternalServerError, "邀请服务暂时不可用，请稍后重试");
            }

            if (payload is null)
                throw new KnowException(HttpStatusCode.Gone, "邀请链接已过期或已失效");
            if (payload.InviteeId != currentUserId)
                throw new KnowException(HttpStatusCode.Forbidden, "该邀请不是发给当前账号的");
            return (normalizedLink, payload);
        }

        private static string NormalizeInvitationLink(string? link)
        {
            var raw = (link ?? string.Empty).Trim();
            if (raw.Length == 0)
                throw new KnowException(HttpStatusCode.BadRequest, "邀请链接不能为空");

            // 兼容前端传入完整 URL 或站内路径，统一归一化成站内路径后再哈希
            if (Uri.TryCreate(raw, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                raw = uri.AbsolutePath;
            }
            var cutIndex = raw.IndexOfAny(new[] { '?', '#' });
            if (cutIndex >= 0)
                raw = raw[..cutIndex];
            if (!raw.StartsWith('/'))
                raw = "/" + raw;
            raw = raw.TrimEnd('/');
            if (!raw.StartsWith(InvitationPathPrefix, StringComparison.OrdinalIgnoreCase))
                throw new KnowException(HttpStatusCode.BadRequest, "邀请链接格式不正确");

            var token = raw[InvitationPathPrefix.Length..];
            if (token.Length == 0 || token.Any(c => !(char.IsLetterOrDigit(c) || c == '-' || c == '_')))
                throw new KnowException(HttpStatusCode.BadRequest, "邀请链接格式不正确");

            return InvitationPathPrefix + token;
        }

        private async Task<SpaceInvitationPayload?> ConsumeInvitationAsync(string normalizedLink, CancellationToken ct)
        {
            try
            {
                return await _invitationStore.ConsumeInvitationAsync(normalizedLink, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ConsumeInvitationAsync redis failed");
                throw new KnowException(HttpStatusCode.InternalServerError, "邀请服务暂时不可用，请稍后重试");
            }
        }

        private async Task RemoveInvitationQuietlyAsync(string normalizedLink, CancellationToken ct)
        {
            try
            {
                await _invitationStore.ConsumeInvitationAsync(normalizedLink, ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "清理邀请链接失败");
            }
        }

        private async Task<string> GetUserNameAsync(Guid userId, CancellationToken ct)
        {
            try
            {
                var user = await _userRepository.GetUserById(userId, ct);
                return string.IsNullOrWhiteSpace(user.DisplayName) ? user.EmailLower : user.DisplayName;
            }
            catch (KnowException)
            {
                return "未知用户";
            }
        }

        private async Task TrySendNoticeAsync(Guid createdBy, Guid recipientId, string title, string body, string link, CancellationToken ct)
        {
            if (recipientId == Guid.Empty)
                return;
            try
            {
                await _messageService.SendSystemMessageAsync(createdBy, new[] { recipientId }, title, body, link, ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "SendInvitationNotice failed: recipientId={RecipientId}, title={Title}", recipientId, title);
            }
        }

        private static string GenerateToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(24);
            return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        private static SpaceInvitationResponse ToResponse(SpaceInvitationPayload payload)
        {
            var link = string.IsNullOrWhiteSpace(payload.Link)
                ? $"{InvitationPathPrefix}{payload.Token}"
                : payload.Link;
            return new SpaceInvitationResponse
            {
                Token = payload.Token,
                Link = link,
                SpaceId = payload.SpaceId,
                SpaceName = payload.SpaceName,
                SpaceDescription = payload.SpaceDescription,
                InviterId = payload.InviterId,
                InviterName = payload.InviterName,
                InviterEmail = payload.InviterEmail,
                InviteeId = payload.InviteeId,
                ExpiresAt = payload.ExpiresAt,
            };
        }
    }
}
