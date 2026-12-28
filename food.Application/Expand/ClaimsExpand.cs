using food.Domain.Constants;
using food.Application.Security;
using System.Security.Claims;

namespace food.Application.Expand
{
    public static class ClaimsExpand
    {
        public static List<Claim> ToClaimList(this JWTPayload userClaims)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypeName.SESSION_ID, userClaims.SessionId.ToString()),
                new Claim(ClaimTypeName.JWT_ID, userClaims.JWTId.ToString()),
                new Claim(ClaimTypeName.USER_ID, userClaims.UserId.ToString()),
                new Claim(ClaimTypeName.EMAIL, userClaims.Email),
                new Claim(ClaimTypeName.IS_ADMIN, userClaims.IsAdmin.ToString())
            };

            return claims;
        }

        public static JWTPayload ToJWTPayload(this ClaimsPrincipal principal)
        {
            var claims = principal.Claims;

            _ = Guid.TryParse(claims.FirstOrDefault(f => ClaimTypeName.JWT_ID.Equals(f.Type))?.Value, out var jwtId);
            _ = Guid.TryParse(claims.FirstOrDefault(f => ClaimTypeName.SESSION_ID.Equals(f.Type))?.Value, out var sessionId);
            _ = Guid.TryParse(claims.FirstOrDefault(f => ClaimTypeName.USER_ID.Equals(f.Type))?.Value, out var userId);
            var email = claims.FirstOrDefault(f => ClaimTypeName.EMAIL.Equals(f.Type))?.Value;
            _ = bool.TryParse(claims.FirstOrDefault(f => ClaimTypeName.IS_ADMIN.Equals(f.Type))?.Value, out var isAdmin);

            return new JWTPayload(userId, email, isAdmin, sessionId, jwtId);
        }
    }

}
