using System.Security.Cryptography;
using System.Text;

namespace food.Application.Helper
{
    public static class CacheKeyHelper
    {
        public static string GetRefreshTokenKey(Guid userId)
        {
            return $"auth:refreshToken:{userId}";
        }

        public static string GetVerifyEmailCodeKey(string email)
        {
            return $"verify:email:{email}";
        }

        public static string GetAbandonSessionKey(Guid sessionId)
        {
            return $"auth:abandon_session:{sessionId}";
        }

        public static string GetUnreadMessageCountKey(Guid userId)
        {
            return $"message:unread:{userId}";
        }

        /// <summary>
        /// 链接哈希：SHA-256（UTF-8）小写十六进制。
        /// 相同链接总是得到相同 hash。
        /// </summary>
        public static string HashLink(string link)
        {
            var bytes = Encoding.UTF8.GetBytes(link);
            return Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        }

        /// <summary>
        /// 空间邀请链接哈希：SHA-256（UTF-8）小写十六进制。
        /// 相同规范化邀请链接总是得到相同 hash。
        /// </summary>
        public static string HashInvitationLink(string invitationLink) => HashLink(invitationLink);

        /// <summary>
        /// 通用链接有效期 Redis key：{scope}:{SHA256(规范化链接)}。
        /// scope 如 space:invite / message:link。
        /// </summary>
        public static string GetExpiringLinkKey(string scope, string link)
        {
            var normalizedScope = (scope ?? string.Empty).Trim().TrimEnd(':');
            return $"{normalizedScope}:{HashLink(link)}";
        }

        /// <summary>
        /// 空间邀请 Redis key：space:invite:{SHA256(invitationLink)}。
        /// 例如链接 /invitations/abc 的 key 为 space:invite:&lt;sha256 十六进制&gt;。
        /// </summary>
        public static string GetSpaceInvitationKey(string invitationLink)
            => GetExpiringLinkKey("space:invite", invitationLink);
    }
}
