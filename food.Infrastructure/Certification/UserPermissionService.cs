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
            return Task.FromResult(jwtPayload.IsAdmin);
        }

        public async Task<bool> CurrentUserIsSpaceManagerAsync(JWTPayload jwtPayload, Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = jwtPayload.UserId;
            var currentSpaceRole = await _spaceMemberRepository.GetSpaceMemberRoleBySpaceIdAndUserId(spaceId, currentUserId, ct);
            var result = currentSpaceRole == Domain.Enum.UserRole.OWNER;
            return result;
        }

        public async Task<bool> CurrentUserIsInSpaceAsync(JWTPayload jwtPayload, Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = jwtPayload.UserId;
            var currentSpaceRole = await _spaceMemberRepository.GetSpaceMemberRoleBySpaceIdAndUserId(spaceId, currentUserId, ct);
            var result = currentSpaceRole != Domain.Enum.UserRole.UnKnown;
            return result;
        }
    }
}
