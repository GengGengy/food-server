using food.Application.Infrastructure.Certification;
using food.Application.Infrastructure.Repository;
using food.Application.Security;
using Microsoft.Extensions.Logging;

namespace food.Infrastructure.Certification
{
    public class UserPermissionService : IUserPermissionService
    {
        private readonly ILogger<UserPermissionService> _logger;
        private readonly ISpaceRepository _spaceRepository;

        public UserPermissionService(ILogger<UserPermissionService> logger, ISpaceRepository spaceRepository)
        {
            _logger = logger;
            _spaceRepository = spaceRepository;
        }

        public async Task<bool> CurrentUserIsAdminAsync(JWTPayload jwtPayload, CancellationToken ct = default)
        {
            return jwtPayload.IsAdmin;
        }

        public async Task<bool> CurrentUserIsSpaceManagerAsync(JWTPayload jwtPayload, Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = jwtPayload.UserId;
            var currentSpaceRole = await _spaceRepository.GetSpaceMemberRoleBySpaceIdAndUserId(spaceId, currentUserId);
            return currentSpaceRole == Domain.Enum.UserRole.OWNER;
        }

        public async Task<bool> CurrentUserIsInSpaceAsync(JWTPayload jwtPayload, Guid spaceId, CancellationToken ct = default)
        {
            var currentUserId = jwtPayload.UserId;
            var currentSpaceRole = await _spaceRepository.GetSpaceMemberRoleBySpaceIdAndUserId(spaceId, currentUserId);
            return currentSpaceRole != Domain.Enum.UserRole.UnKnown;

        }
    }
}
