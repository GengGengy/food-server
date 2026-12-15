using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Entities
{
    [Table("spaces")]
    public class Space
    {
        [Key]
        [Column("id")]
        [JsonPropertyName("spaceId")]
        public Guid Id { get; set; }

        [Column("name")]
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [Column("description")]
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [Column("owner_id")]
        [JsonPropertyName("ownerId")]
        public Guid OwnerId { get; set; }

        [Column("created_at")]
        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Column("updated_at")]
        [JsonPropertyName("updatedAt")]
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Column("deleted_at")]
        [JsonPropertyName("deletedAt")]
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
