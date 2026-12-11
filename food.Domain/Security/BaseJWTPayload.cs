using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Security
{
    [DataContract]
    public class BaseJWTPayload
    {
        public BaseJWTPayload() { }
        public BaseJWTPayload(string userId, string email, string displayName, bool admin)
        {
            UserId = userId;
            Email = email;
            DisplayName = displayName;
            Admin = admin;
        }

        [DataMember]
        [JsonPropertyName("user_id")]
        public string UserId { get; set; }

        [DataMember]
        [JsonPropertyName("email")]
        public string Email { get; set; }

        [DataMember]
        [JsonPropertyName("displayName")]
        public string DisplayName { get; set; }

        [DataMember]
        [JsonPropertyName("admin")]
        public bool Admin { get; set; }
    }
}
