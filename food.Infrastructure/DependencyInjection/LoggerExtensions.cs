using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.DependencyInjection
{
    public static class LoggerExtensions
    {
        public static ILoggingBuilder ConfigureLoggingTrace(
            this ILoggingBuilder loggingBuilder,
            IConfiguration configuration)
        {
            if (loggingBuilder is null)
                return loggingBuilder;

            loggingBuilder.Configure(options =>
            {
                options.ActivityTrackingOptions =
                    ActivityTrackingOptions.TraceId |
                    ActivityTrackingOptions.SpanId;
            });

            loggingBuilder.AddSimpleConsole(options =>
            {
                options.IncludeScopes = true;
                options.SingleLine = true;
                options.TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff ";
            });

            return loggingBuilder;
        }
    }
}
