using food.Domain.Constants;
using food.Domain.Security;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Claims;
using System.Text;

namespace food.Infrastructure.Expand
{
    public static class ClaimsExpand
    {
        public static List<Claim> ToClaimList(this JWTPayload userClaims)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypeName.SESSION_ID, userClaims.SessionId.ToString()),
                new Claim(ClaimTypeName.JWT_ID, userClaims.JWTId.ToString()),
                new Claim(ClaimTypeName.USER_ID, userClaims.UserId),
                new Claim(ClaimTypeName.EMAIL, userClaims.Email),
                new Claim(ClaimTypeName.DISPLAYNAME, userClaims.DisplayName),
                new Claim(ClaimTypeName.ADMIN, userClaims.Admin.ToString())
            };

            return claims;
        }

        public static JWTPayload FromClaims(this ClaimsPrincipal principal)
        {
            var claims = principal.Claims;

            Guid.TryParse(claims.FirstOrDefault(f => ClaimTypeName.JWT_ID.Equals(f.Type))?.Value, out var jwtId);
            Guid.TryParse(claims.FirstOrDefault(f => ClaimTypeName.SESSION_ID.Equals(f.Type))?.Value, out var session_id);
            var userId = claims.FirstOrDefault(f => ClaimTypeName.USER_ID.Equals(f.Type))?.Value;
            var email = claims.FirstOrDefault(f => ClaimTypeName.EMAIL.Equals(f.Type))?.Value;
            var displayName = claims.FirstOrDefault(f => ClaimTypeName.DISPLAYNAME.Equals(f.Type))?.Value;
            bool.TryParse(claims.FirstOrDefault(f => ClaimTypeName.ADMIN.Equals(f.Type))?.Value, out var admin);

            return new JWTPayload
            {
                SessionId = session_id,
                JWTId = jwtId,
                UserId = userId,
                Email = email,
                DisplayName = displayName,
                Admin = admin
            };
        }
    }

}
