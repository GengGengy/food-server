using food.Application.Contracts.Responses;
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

        /// <summary>
        /// 管理员获取全部用户，包含未删除
        /// </summary>
        /// <returns></returns>
        public async Task<List<UserResponse>> AdminGetAllUsersByPage()
        {
            throw new NotImplementedException();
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
