namespace food.Api.Extensions
{
    public static class LoggerExtensions
    {
        public static ILoggingBuilder ConfigureApiLogging(this ILoggingBuilder loggingBuilder)
        {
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
