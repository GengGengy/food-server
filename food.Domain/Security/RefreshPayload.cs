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
        public RefreshPayload() { }

        public RefreshPayload(string userId, string email, string displayName, bool admin, Guid sessionId, string refreshTokenHashSHA256)
            : base(userId, email, displayName, admin)
        {
            SessionId = sessionId;
            RefreshTokenHashSHA256 = refreshTokenHashSHA256;
        }

        [DataMember]
        [JsonPropertyName("sessionId")]
        public Guid SessionId { get; set; }

        [DataMember]
        [JsonPropertyName("refresh_token_hash")]
        public string RefreshTokenHashSHA256 { get; set; }
    }
}
