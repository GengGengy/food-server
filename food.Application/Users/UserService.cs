using food.Application.Contracts.Requests;
using food.Application.Contracts.Responses;
using food.Application.Expand;
using food.Application.Helper;
using food.Application.Infrastructure;
using food.Application.Infrastructure.Repository;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Users
{
    public sealed class UserService : IUserService
    {
        private readonly ILogger<UserService> _logger;
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUser _currentUser;

        public UserService(ILogger<UserService> logger, IUserRepository userRepository, ICurrentUser currentUser)
        {
            _logger = logger;
            _userRepository = userRepository;
            _currentUser = currentUser;
        }

        public async Task<UserResponse> GetCurrentUserAsync()
        {
            var jwtPayload = _currentUser.Current();
            var user = await _userRepository.GetUserById(jwtPayload.UserId);
            _logger.LogInformation("GetCurrentUser success, userId={UserId}", jwtPayload.UserId);
            return user.ToResponse();
        }

        public async Task<UserResponse> ModifyCurrentUserAsync(ModifyUserModel modifyUserModel)
        {
            var jwtPayload = _currentUser.Current();
            var user = await _userRepository.ModifyUserAsync(jwtPayload.UserId, modifyUserModel);
            _logger.LogInformation("ModifyCurrentUser success, userId={UserId}", jwtPayload.UserId);
            return user.ToResponse();
        }

        public async Task<CursorTimeIdPageResponse<UserResponse>> AdminGetAllUsersByPage(int pageSize, string? cursor = null)
        {
            var (createTime, id) = CursorCodecHelper.TimeIdDecode(cursor);
            var allUser = await _userRepository.GetUserListByLastIdAsync(pageSize, createTime, id);

            var lastUser = allUser.LastOrDefault();
            return new CursorTimeIdPageResponse<UserResponse>(allUser.Select(s => s.ToResponse()), lastUser?.CreatedAt, lastUser?.Id);
        }

        /// <summary>
        /// 管理员创建用户
        /// </summary>
        /// <returns></returns>
        public async Task<UserResponse> AdminCreateUser()
        {
            throw new NotImplementedException();

        }

        /// <summary>
        /// 管理员修改用户信息
        /// </summary>
        /// <returns></returns>
        public async Task<UserResponse> AdminModifyUser()
        {
            throw new NotImplementedException();

        }

        /// <summary>
        /// 管理员删除用户信息
        /// </summary>
        /// <returns></returns>
        public async Task AdminDeleteUser()
        {
            throw new NotImplementedException();

        }

        /// <summary>
        /// 用户获取全部用户选项
        /// </summary>
        /// <returns></returns>
        public async Task<UserDirectoryItemResponse> GetUserDirectoryItemListByPage()
        {
            throw new NotImplementedException();

        }
    }
}
