using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Entities
{
    [Table("users")]
    public class User
    {
        [Key]
        [Column("id")]
        [JsonPropertyName("userId")]
        public Guid Id { get; set; }
        
        [Column("email_lower")]
        [JsonPropertyName("email")]
        public string EmailLower { get; set; } = string.Empty;

        [Column("password_hash")]
        [JsonIgnore]
        public string PasswordHash { get; set; } = string.Empty;

        [Column("display_name")]
        [JsonPropertyName("displayName")]
        public string DisplayName { get; set; } = string.Empty;

        [Column("is_admin")]
        [JsonPropertyName("isAdmin")]
        public bool IsAdmin { get; set; } = false;

        [Column("allow_send_email")]
        [JsonPropertyName("allowSendEmail")]
        public bool AllowSendEmail { get; set; } = true;

        [Column("created_at")]
        [JsonPropertyName("createAt")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Column("delete_at")]
        [JsonPropertyName("deleteAt")]
        public DateTimeOffset? DeleteAt { get; set; }
    }

    public class ModifyUserModel()
    {
        [JsonPropertyName("password")]
        public string? Password { get; set; }

        [JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        [JsonPropertyName("allowEmail")]
        public bool? AllowEmail { get; set; }
    }
}
