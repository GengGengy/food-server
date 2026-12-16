using food.Application.Infrastructure.Cache;
using food.Application.Infrastructure.Certification;
using food.Application.Infrastructure.Mail;
using food.Application.Infrastructure.Repository;
using food.Infrastructure.Certification;
using food.Infrastructure.Database.Cache;
using food.Infrastructure.Database.Repository;
using food.Infrastructure.Mail;
using Microsoft.Extensions.DependencyInjection;

namespace food.Infrastructure.DependencyInjection
{
    public static class ServicesRegisterExtensions
    {
        public static IServiceCollection ServicesRegister(
            this IServiceCollection services)
        {

            services.AddSingleton<IJwtIssuer, JwtIssuer>();
            services.AddScoped<IMailProvide, MailProvide>();
            services.AddScoped<IVerificationCodeStore, RedisVerificationCodeStore>();
            services.AddScoped<UserRepository>();
            services.AddScoped<IUserRepository>(sp => sp.GetRequiredService<UserRepository>());

            return services;
        }
    }
}
