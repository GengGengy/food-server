using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Helper
{
    public sealed class CacheKeyHelper
    {
        public static string GetSessionKey(string userId)
        {
            return $"auth:session:{userId}";
        }

        public static string GetRefreshTokenKey(string userId)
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
    }
}
