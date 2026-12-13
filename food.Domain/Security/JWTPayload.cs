using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Timers;

namespace food.Domain.Security
{
    public sealed class JWTPayload : BaseJWTPayload
    {
        public JWTPayload() { }

        public JWTPayload(Guid userId, string email, bool isAdmin, Guid sessionId, Guid jwtId)
            : base(userId, email, isAdmin)
        {
            SessionId = sessionId;
            JWTId = jwtId;
        }

        [JsonPropertyName("sessionId")]
        public Guid SessionId { get; set; }

        [JsonPropertyName("jwt_id")]
        public Guid JWTId { get; set; }
    }
}
