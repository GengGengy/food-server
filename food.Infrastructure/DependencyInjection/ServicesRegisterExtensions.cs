using food.Application.Auth;
using food.Infrastructure.Auth;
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
            services.AddSingleton<IAuthenticator, Authenticator>();

            return services;
        }
    }
}
