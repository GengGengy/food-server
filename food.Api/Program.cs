using food.Api.Extensions;
using food.Api.Identity;
using food.Api.Middleware;
using food.Api.Validation;
using food.Application;
using food.Application.Infrastructure;
using food.Infrastructure.DependencyInjection;
using System.Text.Json.Serialization;

namespace food.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 创建 Web 应用程序的主机构建器，用于配置服务（DI）和中间件管道
            var builder = WebApplication.CreateBuilder(args);

            //========================================== 1. 服务注册阶段 (Services)==========================================

            // 控制器 + 模型校验失败统一响应
            builder.Services.AddControllers()
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = ValidationResponseFactory.CreateResponse;
                })
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });
            // OpenAPI（.NET 9 内置）
            builder.Services.AddOpenApi();
            // HttpContext 访问器与当前用户上下文（表现层关注点）
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUser, CurrentUser>();
            // Web 宿主关注点：认证 / 跨域 / 健康检查 / 日志
            builder.Services.AddJwtAuthentication(builder.Configuration);
            builder.Services.AddApiCors(builder.Configuration);
            builder.Services.AddApiHealthChecks(builder.Configuration);
            builder.Logging.ConfigureApiLogging();
            // Application 用例服务
            builder.Services.AddApplication();
            // 基础设施：缓存 / 数据库 / 仓储 / 邮件 / 启动初始化
            builder.Services.AddInfrastructure(builder.Configuration);
            var app = builder.Build();

            // ==========================================2. 中间件管道阶段 (Middleware Pipeline) - 顺序极其重要==========================================

            //全局异常拦截
            app.UseMiddleware<GlobalErrorMiddleware>();
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }
            app.UseHttpsRedirection();
            // 跨域必须在认证/授权之前，且通常在路由之前
            app.UseCors();
            app.UseAuthentication();
            app.UseMiddleware<JwtRedisMiddleware>();
            app.UseAuthorization();
            app.MapControllers();
            app.MapApiHealthChecks();

            app.Run();
        }
    }
}
