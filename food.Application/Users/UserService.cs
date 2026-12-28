using food.Application.Contracts.Requests.UserAndAuth;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.UserAndAuth;
using food.Application.Expand;
using food.Application.Helper;
using food.Application.Infrastructure;
using food.Application.Infrastructure.Certification;
using food.Application.Infrastructure.Repository;
using food.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using System.Net;

namespace food.Application.Users
{
    public sealed class UserService : IUserService
    {
        private readonly ILogger<UserService> _logger;
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IJwtTokenManager _jwtTokenManager;

        public UserService(
            ILogger<UserService> logger,
            IUserRepository userRepository,
            ICurrentUser currentUser,
            IJwtTokenManager jwtTokenManager)
        {
            _logger = logger;
            _userRepository = userRepository;
            _currentUser = currentUser;
            _jwtTokenManager = jwtTokenManager;
        }

        public async Task<UserResponse> GetCurrentUserAsync(CancellationToken ct = default)
        {
            var jwtPayload = _currentUser.Current();
            _logger.LogInformation("GetCurrentUser start: userId={UserId}", jwtPayload.UserId);
            var user = await _userRepository.GetUserByIdAsync(jwtPayload.UserId, false, ct: ct)
                ?? throw new KnowException(HttpStatusCode.NotFound, "当前用户不存在");
            _logger.LogInformation("GetCurrentUser success: userId={UserId}", jwtPayload.UserId);
            return user.ToResponse();
        }

        public async Task<UserResponse> ModifyCurrentUserAsync(ModifyUserModel modifyUserModel, CancellationToken ct = default)
        {
            var jwtPayload = _currentUser.Current();
            var email = jwtPayload.Email;
            _logger.LogInformation("ModifyCurrentUser start: userId={UserId}", jwtPayload.UserId);
            var user = await _userRepository.ModifyUserAsync(jwtPayload.UserId, modifyUserModel.DisplayName, modifyUserModel.Password.ToHash_SHA256(email.ToLowerInvariant()), modifyUserModel.AllowEmail, ct);
            _logger.LogInformation("ModifyCurrentUser success: userId={UserId}", jwtPayload.UserId);
            return user.ToResponse();
        }

        public async Task<CursorTimeIdPageResponse<UserResponse>> AdminGetAllUsersByPageAsync(int pageSize, string search, string? cursor = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
                throw new KnowException($"无效的分页大小：{pageSize}");
            var (createTime, id) = CursorCodecHelper.TimeIdDecode(cursor);
            _logger.LogInformation("AdminGetAllUsersByPage start: pageSize={PageSize}, search={Search}", pageSize, search);

            var allUser = await _userRepository.GetUserListByLastIdAsync(pageSize, createTime, id, search: search, ct: ct);
            _logger.LogInformation("AdminGetAllUsersByPage success: count={Count}", allUser.Count);

            var lastUser = allUser.LastOrDefault();
            return new CursorTimeIdPageResponse<UserResponse>(allUser.Select(s => s.ToResponse()), lastUser?.CreatedAt, lastUser?.Id);
        }

        public async Task<UserResponse> AdminCreateUserAsync(NoCheckEmailCreateUserModel createUserModel, CancellationToken ct = default)
        {
            _logger.LogInformation("AdminCreateUser start: email={Email}, isAdmin={IsAdmin}", createUserModel.Email, createUserModel.IsAdmin);
            var user = await _userRepository.CreateUserAsync(
                createUserModel.Email,
                createUserModel.Password.ToHash_SHA256(createUserModel.Email.ToLowerInvariant()),
                createUserModel.DisplayName,
                createUserModel.IsAdmin,
                ct);
            _logger.LogInformation("AdminCreateUser success: userId={UserId}", user.Id);
            return user.ToResponse();
        }

        public async Task<UserResponse> AdminModifyUserAsync(Guid userId, ModifyUserModel modifyUserModel, CancellationToken ct = default)
        {
            var existUser = await _userRepository.GetUserByIdAsync(userId, ct: ct)
                ?? throw new KnowException(HttpStatusCode.NotFound, "当前用户不存在");
            _logger.LogInformation("AdminModifyUser start: userId={UserId}", userId);
            var user = await _userRepository.ModifyUserAsync(userId, modifyUserModel.DisplayName, modifyUserModel.Password.ToHash_SHA256(existUser.EmailLower.ToLowerInvariant()), modifyUserModel.AllowEmail, ct)
            _logger.LogInformation("AdminModifyUser success: userId={UserId}", userId);
            return user.ToResponse();
        }

        public async Task<UserResponse> AdminDeleteUserAsync(Guid userId, CancellationToken ct = default)
        {
            var currentUserId = _currentUser.Current().UserId;
            if (userId == currentUserId)
            {
                _logger.LogWarning("AdminDeleteUser rejected: 不能删除当前登录账号 userId={UserId}", userId);
                throw new KnowException(HttpStatusCode.BadRequest, "不能删除当前登录账号");
            }

            _logger.LogInformation("AdminDeleteUser start: userId={UserId}", userId);
            var user = await _userRepository.DeleteUserAsync(userId, ct)
                ?? throw new KnowException(HttpStatusCode.NotFound, "当前用户不存在");

            // 删除用户后撤销其会话：删除 refresh token，并把 sessionId 写入 Redis 废弃会话黑名单
            await _jwtTokenManager.RevokeAsync(userId, ct);
            _logger.LogInformation("AdminDeleteUser success: userId={UserId}, session revoked", userId);

            return user.ToResponse();
        }

        public async Task<UserResponse> AdminRestoreUserAsync(Guid userId, CancellationToken ct = default)
        {
            _logger.LogInformation("AdminRestoreUser start: userId={UserId}", userId);
            var user = await _userRepository.RestoreUserAsync(userId, ct)
                ?? throw new KnowException(HttpStatusCode.NotFound, "当前用户不存在");
            _logger.LogInformation("AdminRestoreUser success: userId={UserId}", userId);
            return user.ToResponse();
        }

        public async Task<CursorTimeIdPageResponse<UserDirectoryItemResponse>> GetUserDirectoryItemListByPageAsync(int pageSize, string search, string? cursor = null, CancellationToken ct = default)
        {
            if (pageSize <= 0)
                throw new KnowException($"无效的分页大小：{pageSize}");

            var (createTime, id) = CursorCodecHelper.TimeIdDecode(cursor);
            _logger.LogInformation("GetUserDirectoryItemListByPage start: pageSize={PageSize}, search={Search}", pageSize, search);

            var allUser = await _userRepository.GetUserListByLastIdAsync(pageSize, createTime, id, isDelete: false, search: search, ct: ct);
            _logger.LogInformation("GetUserDirectoryItemListByPage success: count={Count}", allUser.Count);

            var lastUser = allUser.LastOrDefault();
            return new CursorTimeIdPageResponse<UserDirectoryItemResponse>(allUser.Select(s => s.ToDirectoryItemResponse()), lastUser?.CreatedAt, lastUser?.Id);
        }
    }
}
