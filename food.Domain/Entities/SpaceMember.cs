using food.Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Entities
{
    [Table("space_members")]
    public class SpaceMember
    {
        [Key]
        [Column("id")]
        [JsonPropertyName("memberId")]
        public Guid Id { get; set; }

        [Column("space_id")]
        [JsonPropertyName("spaceId")]
        public Guid SpaceId { get; set; }

        [Column("user_id")]
        [JsonPropertyName("userId")]
        public Guid UserId { get; set; }

        [Column("role", TypeName = "user_role")]
        [JsonPropertyName("role")]
        public UserRole Role { get; set; } = UserRole.MEMBER;

        [Column("can_manage")]
        [JsonPropertyName("canManage")]
        public bool CanManage { get; set; } = false;

        [Column("created_at")]
        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
