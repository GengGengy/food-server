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
    }
}
