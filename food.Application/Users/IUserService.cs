using food.Application.Contracts.Requests.UserAndAuth;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.UserAndAuth;
using food.Application.Helper;
using food.Application.Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Users
{
    public interface IUserService
    {
        /// <summary>
        /// 获取当前登录用户信息
        /// </summary>
        /// <returns></returns>
        Task<UserResponse> GetCurrentUserAsync(CancellationToken ct = default);

        /// <summary>
        /// 修改当前用户信息
        /// </summary>
        /// <param name="modifyUserModel"></param>
        /// <returns></returns>
        Task<UserResponse> ModifyCurrentUserAsync(ModifyUserModel modifyUserModel, CancellationToken ct = default);

        /// <summary>
        /// 管理员分页获取当前全部用户列表
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="lastDataCreateDateTimeOffset"></param>
        /// <param name="lastDataId"></param>
        /// <returns></returns>
        Task<CursorTimeIdPageResponse<UserResponse>> AdminGetAllUsersByPageAsync(int pageSize, string search, string? cursor = null, CancellationToken ct = default);

        /// <summary>
        /// 管理员创建用户
        /// </summary>
        /// <returns></returns>
        Task<UserResponse> AdminCreateUserAsync(NoCheckEmailCreateUserModel createUserModel, CancellationToken ct = default);

        /// <summary>
        /// 管理员修改用户信息
        /// </summary>
        /// <returns></returns>
        Task<UserResponse> AdminModifyUserAsync(Guid userId, ModifyUserModel modifyUserModel, CancellationToken ct = default);

        /// <summary>
        /// 管理员删除用户信息
        /// </summary>
        /// <returns></returns>
        Task<UserResponse> AdminDeleteUserAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// 管理员恢复已删除用户
        /// </summary>
        Task<UserResponse> AdminRestoreUserAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// 用户获取全部用户选项
        /// </summary>
        /// <returns></returns>
        Task<CursorTimeIdPageResponse<UserDirectoryItemResponse>> GetUserDirectoryItemListByPageAsync(int pageSize, string search, string? cursor = null, CancellationToken ct = default);
    }
}
