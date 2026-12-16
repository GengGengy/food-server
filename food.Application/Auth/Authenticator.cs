using food.Application.Contracts.Requests;
using food.Application.Contracts.Responses;
using food.Application.Expand;
using food.Application.Infrastructure;
using food.Application.Infrastructure.Cache;
using food.Application.Infrastructure.Certification;
using food.Application.Infrastructure.Mail;
using food.Application.Infrastructure.Repository;
using food.Domain.Constants;
using food.Domain.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace food.Application.Auth
{
    public sealed class Authenticator : IAuthenticator
    {
        private readonly IJwtIssuer _jwtIssuer;
        private readonly IVerificationCodeStore _verificationCodeStore;
        private readonly ICurrentUser _currentUser;
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly IMailProvide _mailProvide;
        private readonly ILogger<Authenticator> _logger;

        public Authenticator(
            IJwtIssuer jwtIssuer,
            IVerificationCodeStore verificationCodeStore,
            ICurrentUser currentUser,
            IUserRepository userRepository,
            IConfiguration configuration,
            IMailProvide mailProvide,
            ILogger<Authenticator> logger)
        {
            _jwtIssuer = jwtIssuer;
            _verificationCodeStore = verificationCodeStore;
            _currentUser = currentUser;
            _userRepository = userRepository;
            _configuration = configuration;
            _mailProvide = mailProvide;
            _logger = logger;
        }

        public async Task RegisterAsync(RegisterModel registerModel, CancellationToken ct = default)
        {
            _logger.LogInformation("Register start, email={Email}", registerModel.Email);

            var existVerificationCode = await _verificationCodeStore.GetAsync(registerModel.Email, ct);
            if (existVerificationCode is null || !registerModel.VerificationCode.Equals(existVerificationCode))
                throw new KnowException("请输入正确的验证码");

            var createUser = await _userRepository.CreateUserAsync(
                registerModel.Email,
                registerModel.Password.ToHash_SHA256(),
                registerModel.DisplayName);
            if (createUser.Id == default)
                throw new KnowException("注册用户失败");

            await _verificationCodeStore.RemoveAsync(registerModel.Email, ct);
            _logger.LogInformation("Register success, userId={UserId}", createUser.Id);
        }

        public async Task<UserTokenResponse> LoginAsync(LoginModel loginModel, CancellationToken ct = default)
        {
            _logger.LogInformation("Login start, email={Email}", loginModel.Email);

            var user = await _userRepository.GetUserByEmail(loginModel.Email)
                ?? throw new KnowException("该邮箱还未注册");

            if (!loginModel.Password.ToHash_SHA256().Equals(user.PasswordHash))
                throw new KnowException("输入的密码错误");

            var tokenModel = await _jwtIssuer.IssueAsync(user.Id, user.EmailLower, user.IsAdmin);

            return new UserTokenResponse
            {
                AccessToken = tokenModel.AccessToken,
                RefreshToken = tokenModel.RefreshToken,
                User = user.ToResponse()
            };
        }

        public async Task<UserTokenResponse> RefreshLoginAsync(RefreshTokenModel refreshTokenModel, CancellationToken ct = default)
        {
            var jwtPayload = _currentUser.Current();
            var user = await _userRepository.GetUserById(jwtPayload.UserId);
            var tokenModel = await _jwtIssuer.RefreshAsync(
                jwtPayload.UserId, refreshTokenModel.RefreshToken, jwtPayload.SessionId);

            _logger.LogInformation("RefreshLogin success, userId={UserId}", jwtPayload.UserId);

            return new UserTokenResponse
            {
                AccessToken = tokenModel.AccessToken,
                RefreshToken = tokenModel.RefreshToken,
                User = user.ToResponse()
            };
        }

        public async Task LogoutAsync(CancellationToken ct = default)
        {
            var jwtPayload = _currentUser.Current();
            await _jwtIssuer.RevokeAsync(jwtPayload.UserId);
            _logger.LogInformation("Logout success, userId={UserId}", jwtPayload.UserId);
        }

        public async Task SendRegisterEmailAsync(string email, CancellationToken ct = default)
        {
            int.TryParse(_configuration["MailSettings:VerifyEmailCodeExpireMinutes"], out var expireMinutes);
            int.TryParse(_configuration["MailSettings:GetLimitMin"], out var getLimitMin);
            _logger.LogInformation(
                "SendRegisterEmail start, email={Email}, expireMinutes={ExpireMinutes}, getLimitMin={GetLimitMin}",
                email, expireMinutes, getLimitMin);

            if (getLimitMin > 0)
            {
                var remaining = await _verificationCodeStore.GetRemainingTtlAsync(email, ct);
                if (remaining.HasValue)
                {
                    var remainingMinutes = remaining.Value.TotalMinutes;
                    if (expireMinutes - remainingMinutes < getLimitMin)
                        throw new KnowException($"当前邮箱获取验证码过于频繁，请{getLimitMin}分钟后再次尝试");
                }
            }

            if (await _userRepository.GetUserByEmail(email) is not null)
                throw new KnowException("当前邮箱已经被注册，请返回登录或更换邮箱");

            var verificationCode = 6.RandomNumString();
            await _verificationCodeStore.SetAsync(email, verificationCode, TimeSpan.FromMinutes(expireMinutes), ct);

            var emailTitle = MailMessageTemplate.GetRegisterEmailTitle();
            var emailContent = MailMessageTemplate.GetRegisterEmailContent(verificationCode, expireMinutes);

            await _mailProvide.SendByYeahAsync(email, emailTitle, emailContent);
            _logger.LogInformation("SendRegisterEmail success, email={Email}", email);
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
    }
}
