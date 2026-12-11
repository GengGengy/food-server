using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Security
{
    [DataContract]
    public sealed class RefreshPayload : BaseJWTPayload
    {
        public RefreshPayload(string userId, string email, string displayName, bool admin, Guid sessionId)
            : base(userId, email, displayName, admin)
        {
            SessionId = sessionId;
        }

        [DataMember]
        [JsonPropertyName("sessionId")]
        public Guid SessionId { get; set; }
    }
}
