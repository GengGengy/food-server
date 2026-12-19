using food.Application.Contracts.Requests.UserAndAuth;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.UserAndAuth;
using food.Application.Expand;
using food.Application.Helper;
using food.Application.Infrastructure;
using food.Application.Infrastructure.Repository;
using food.Domain.Entities;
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

        public async Task<UserResponse> GetCurrentUserAsync(CancellationToken ct = default)
        {
            var jwtPayload = _currentUser.Current();
            var user = await _userRepository.GetUserById(jwtPayload.UserId);
            _logger.LogInformation("GetCurrentUser success, userId={UserId}", jwtPayload.UserId);
            return user.ToResponse();
        }

        public async Task<UserResponse> ModifyCurrentUserAsync(ModifyUserModel modifyUserModel, CancellationToken ct = default)
        {
            var jwtPayload = _currentUser.Current();
            var user = await _userRepository.ModifyUserAsync(jwtPayload.UserId, modifyUserModel);
            _logger.LogInformation("ModifyCurrentUser success, userId={UserId}", jwtPayload.UserId);
            return user.ToResponse();
        }

        public async Task<CursorTimeIdPageResponse<UserResponse>> AdminGetAllUsersByPageAsync(int pageSize, string search, string? cursor = null, CancellationToken ct = default)
        {
            var (createTime, id) = CursorCodecHelper.TimeIdDecode(cursor);
            var allUser = await _userRepository.GetUserListByLastIdAsync(pageSize, createTime, id, search: search);

            var lastUser = allUser.LastOrDefault();
            return new CursorTimeIdPageResponse<UserResponse>(allUser.Select(s => s.ToResponse()), lastUser?.CreatedAt, lastUser?.Id);
        }

        public async Task<UserResponse> AdminCreateUserAsync(NoCheckEmailCreateUserModel createUserModel, CancellationToken ct = default)
        {
            var user = await _userRepository.CreateUserAsync(createUserModel.Email, createUserModel.Password.ToHash_SHA256(), createUserModel.DisplayName, createUserModel.IsAdmin);
            return user.ToResponse();
        }

        public async Task<UserResponse> AdminModifyUserAsync(Guid userId, ModifyUserModel modifyUserModel, CancellationToken ct = default)
        {
            var user = await _userRepository.ModifyUserAsync(userId, modifyUserModel);
            return user.ToResponse();
        }

        //TODO 删除用户，需要对空间转交
        public async Task<UserResponse> AdminDeleteUserAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _userRepository.DeleteUserAsync(userId);
            return user.ToResponse();
        }

        public async Task<UserResponse> AdminRestoreUserAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _userRepository.RestoreUserAsync(userId);
            return user.ToResponse();
        }

        public async Task<CursorTimeIdPageResponse<UserDirectoryItemResponse>> GetUserDirectoryItemListByPageAsync(int pageSize, string search, string? cursor = null, CancellationToken ct = default)
        {
            var (createTime, id) = CursorCodecHelper.TimeIdDecode(cursor);
            var allUser = await _userRepository.GetUserListByLastIdAsync(pageSize, createTime, id, isDelete: false, search: search);

            var lastUser = allUser.LastOrDefault();
            return new CursorTimeIdPageResponse<UserDirectoryItemResponse>(allUser.Select(s => s.ToDirectoryItemResponse()), lastUser?.CreatedAt, lastUser?.Id);
        }
    }
}
