using food.Application.Infrastructure.Certification;
using food.Application.Security;
using Microsoft.Extensions.Logging;

namespace food.Infrastructure.Certification
{
    public class UserPermissionService : IUserPermissionService
    {
        private readonly ILogger<UserPermissionService> _logger;

        public UserPermissionService(ILogger<UserPermissionService> logger)
        {
            _logger = logger;
        }

        public async Task<bool> CurrentUserIsAdminAsync(JWTPayload jwtPayload, CancellationToken ct = default)
        {
            return jwtPayload.IsAdmin;
        }

        public async Task<bool> CurrentUserIsSpaceManagerAsync(JWTPayload jwtPayload, Guid spaceId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
