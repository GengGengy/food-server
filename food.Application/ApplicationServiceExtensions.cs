using food.Application.Auth;
using food.Application.Infrastructure.Repository;
using food.Application.Invitations;
using food.Application.Messages;
using food.Application.Spaces;
using food.Application.Users;
using Microsoft.Extensions.DependencyInjection;

namespace food.Application
{
    public static class ApplicationServiceExtensions
    {
        /// <summary>
        /// 注册 Application 层的用例服务，由 Api 组合根调用。
        /// </summary>
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthenticator, Authenticator>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ISpaceService, SpaceService>();
            services.AddScoped<IInvitationService, InvitationService>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<IUnitRepository, UnitRepository>();
            return services;
        }
    }
}
