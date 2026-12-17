using food.Application.Contracts.Requests;
using food.Application.Contracts.Responses;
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
        Task<UserResponse> GetCurrentUserAsync();

        /// <summary>
        /// 修改当前用户信息
        /// </summary>
        /// <param name="modifyUserModel"></param>
        /// <returns></returns>
        Task<UserResponse> ModifyCurrentUserAsync(ModifyUserModel modifyUserModel);

        /// <summary>
        /// 管理员分页获取当前全部用户列表
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="lastDataCreateDateTimeOffset"></param>
        /// <param name="lastDataId"></param>
        /// <returns></returns>
        Task<CursorTimeIdPageResponse<UserResponse>> AdminGetAllUsersByPage(int pageSize, string? cursor = null);
    }
}
