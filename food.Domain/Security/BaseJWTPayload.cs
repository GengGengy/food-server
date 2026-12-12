using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Security
{
    public class BaseJWTPayload
    {
        public BaseJWTPayload() { }
        public BaseJWTPayload(string userId, string email, string displayName, bool isAdmin)
        {
            UserId = userId;
            Email = email;
            DisplayName = displayName;
            IsAdmin = isAdmin;
        }

        [JsonPropertyName("user_id")]
        public string UserId { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("displayName")]
        public string DisplayName { get; set; }

        [JsonPropertyName("is_admin")]
        public bool IsAdmin { get; set; }
    }
}
