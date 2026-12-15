using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Entities
{
    [Table("messages")]
    public class Message
    {
        [Key]
        [Column("id")]
        [JsonPropertyName("messageId")]
        public Guid Id { get; set; }

        [Column("scope")]
        [JsonPropertyName("scope")]
        public string Scope { get; set; } = string.Empty;

        [Column("space_id")]
        [JsonPropertyName("spaceId")]
        public Guid? SpaceId { get; set; }

        [Column("user_id")]
        [JsonPropertyName("userId")]
        public Guid? UserId { get; set; }

        [Column("title")]
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [Column("body")]
        [JsonPropertyName("body")]
        public string Body { get; set; } = string.Empty;

        [Column("link")]
        [JsonPropertyName("link")]
        public string Link { get; set; } = string.Empty;

        [Column("created_by")]
        [JsonPropertyName("createdBy")]
        public Guid? CreatedBy { get; set; }

        [Column("created_at")]
        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
