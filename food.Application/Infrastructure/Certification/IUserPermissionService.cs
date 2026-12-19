using food.Application.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Infrastructure.Certification
{
    public interface IUserPermissionService
    {
        /// <summary>
        /// 判断当前用户是否拥有管理员权限
        /// </summary>
        /// <param name="jwtPayload"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<bool> CurrentUserIsAdminAsync(JWTPayload jwtPayload, CancellationToken ct = default);

        /// <summary>
        /// 判断当前用户是否拥有空间管理权限
        /// </summary>
        /// <param name="jwtPayload"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<bool> CurrentUserIsSpaceManagerAsync(JWTPayload jwtPayload, Guid spaceId, CancellationToken ct = default);

        /// <summary>
        /// 判断当前用户是否在当前空间内
        /// </summary>
        /// <param name="jwtPayload"></param>
        /// <param name="spaceId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<bool> CurrentUserIsInSpaceAsync(JWTPayload jwtPayload, Guid spaceId, CancellationToken ct = default);
    }
}
