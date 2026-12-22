using food.Application.Infrastructure.Certification;
using food.Application.Infrastructure.Repository;
using food.Application.Security;
using Microsoft.Extensions.Logging;

namespace food.Infrastructure.Certification
{
    public class UserPermissionService : IUserPermissionService
    {
        private readonly ILogger<UserPermissionService> _logger;
        private readonly ISpaceMemberRepository _spaceMemberRepository;

        public UserPermissionService(ILogger<UserPermissionService> logger, ISpaceMemberRepository spaceMemberRepository)
        {
            _logger = logger;
            _spaceMemberRepository = spaceMemberRepository;
        }

        public Task<bool> CurrentUserIsAdminAsync(JWTPayload jwtPayload, CancellationToken ct = default)
        {
            _logger.LogInformation("权限检查-管理员: userId={UserId}, isAdmin={IsAdmin}", jwtPayload.UserId, jwtPayload.IsAdmin);
            return Task.FromResult(jwtPayload.IsAdmin);
        }

        public async Task<bool> CurrentUserIsSpaceManagerAsync(JWTPayload jwtPayload, Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = jwtPayload.UserId;
            var currentSpaceRole = await _spaceMemberRepository.GetSpaceMemberRoleBySpaceIdAndUserId(spaceId, currentUserId, ct);
            var result = currentSpaceRole == Domain.Enum.UserRole.OWNER;
            _logger.LogInformation("权限检查-空间管理: userId={UserId}, spaceId={SpaceId}, role={Role}, result={Result}",
                currentUserId, spaceId, currentSpaceRole, result);
            return result;
        }

        public async Task<bool> CurrentUserIsInSpaceAsync(JWTPayload jwtPayload, Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = jwtPayload.UserId;
            var currentSpaceRole = await _spaceMemberRepository.GetSpaceMemberRoleBySpaceIdAndUserId(spaceId, currentUserId, ct);
            var result = currentSpaceRole != Domain.Enum.UserRole.UnKnown;
            _logger.LogInformation("权限检查-空间成员: userId={UserId}, spaceId={SpaceId}, role={Role}, result={Result}",
                currentUserId, spaceId, currentSpaceRole, result);
            return result;
        }
    }
}
