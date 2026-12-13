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
        public BaseJWTPayload(Guid userId, string email, bool isAdmin)
        {
            UserId = userId;
            Email = email;
            IsAdmin = isAdmin;
        }

        [JsonPropertyName("user_id")]
        public Guid UserId { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("is_admin")]
        public bool IsAdmin { get; set; }
    }
}
