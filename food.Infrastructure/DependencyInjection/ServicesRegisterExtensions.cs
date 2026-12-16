using food.Application.Auth;
using food.Application.Infrastructure.Cache;
using food.Application.Infrastructure.Certification;
using food.Application.Infrastructure.Mail;
using food.Infrastructure.Certification;
using food.Infrastructure.Database;
using food.Infrastructure.Database.Cache;
using food.Infrastructure.Database.Repository;
using food.Infrastructure.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.DependencyInjection
{
    public static class ServicesRegisterExtensions
    {
        public static IServiceCollection ServicesRegister(
            this IServiceCollection services)
        {

            services.AddSingleton<IJwtIssuer, JwtIssuer>();
            services.AddScoped<IAuthenticator, Authenticator>();
            services.AddScoped<IMailProvide, MailProvide>();
            services.AddScoped<IVerificationCodeStore, RedisVerificationCodeStore>();
            services.AddScoped<UserRepository>();

            return services;
        }
    }
}
