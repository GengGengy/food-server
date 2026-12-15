using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Entities
{
    [Table("space_member_notes")]
    public class SpaceMemberNote
    {
        [Key]
        [Column("id")]
        [JsonPropertyName("noteId")]
        public Guid Id { get; set; }

        [Column("space_id")]
        [JsonPropertyName("spaceId")]
        public Guid SpaceId { get; set; }

        [Column("author_id")]
        [JsonPropertyName("authorId")]
        public Guid AuthorId { get; set; }

        [Column("target_id")]
        [JsonPropertyName("targetId")]
        public Guid TargetId { get; set; }

        [Column("note")]
        [JsonPropertyName("note")]
        public string Note { get; set; } = string.Empty;

        [Column("created_at")]
        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Column("updated_at")]
        [JsonPropertyName("updatedAt")]
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
