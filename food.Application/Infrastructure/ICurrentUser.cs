using food.Application.Security;

namespace food.Application.Infrastructure
{
    /// <summary>
    /// 当前登录用户上下文，由宿主层实现，Application 不依赖 ASP.NET Core。
    /// </summary>
    public interface ICurrentUser
    {
        JWTPayload Current();

        JWTPayload CurrentAllowExpired();
    }
}
