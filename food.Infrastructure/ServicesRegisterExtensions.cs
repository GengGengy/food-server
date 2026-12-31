using food.Application.Infrastructure.Cache;
using food.Application.Infrastructure.Certification;
using food.Application.Infrastructure.Mail;
using food.Application.Infrastructure.Repository;
using food.Infrastructure.Certification;
using food.Infrastructure.Database.Cache;
using food.Infrastructure.Database.Repository;
using food.Infrastructure.Mail;
using Microsoft.Extensions.DependencyInjection;

namespace food.Infrastructure
{
    public static class ServicesRegisterExtensions
    {
        public static IServiceCollection ServicesRegister(
            this IServiceCollection services)
        {

            services.AddSingleton<IJwtTokenStore, RedisJwtTokenStore>();
            services.AddSingleton<IJwtTokenManager, JwtTokenManager>();
            services.AddScoped<IMailProvide, MailProvide>();
            services.AddScoped<IVerificationCodeStore, RedisVerificationCodeStore>();
            services.AddScoped<ILinkExpiryService, RedisLinkExpiryService>();
            services.AddScoped<IMessageUnreadCountStore, RedisMessageUnreadCountStore>();
            services.AddScoped<ISpaceInvitationStore, RedisSpaceInvitationStore>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ISpaceRepository, SpaceRepository>();
            services.AddScoped<ISpaceMemberRepository, SpaceMemberRepository>();
            services.AddScoped<IMessageRepository, MessageRepository>();
            services.AddScoped<IUserPermissionService, UserPermissionService>();
            services.AddScoped<IUnitRepository, UnitRepository>();

            return services;
        }
    }
}
