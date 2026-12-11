using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Timers;

namespace food.Domain.Security
{
    [DataContract]
    public sealed class JWTPayload : BaseJWTPayload
    {
        public JWTPayload(string userId, string email, string displayName, bool admin, Guid sessionId, Guid jwtId)
            : base(userId, email, displayName, admin)
        {
            SessionId = Guid.NewGuid();
            JWTId = Guid.NewGuid();
        }

        [DataMember]
        [JsonPropertyName("sessionId")]
        public Guid SessionId { get; set; }

        [DataMember]
        [JsonPropertyName("jwt_id")]
        public Guid JWTId { get; set; }
    }
}
