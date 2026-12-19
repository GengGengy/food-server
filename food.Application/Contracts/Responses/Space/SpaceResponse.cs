using food.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Responses.Space
{
    public sealed class SpaceResponse
    {
        [JsonPropertyName("spaceId")]
        public Guid Id { get; set; }

        [JsonPropertyName("name")]
        public string Name{ get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("creatorId")]
        public Guid CreatorId { get; set; }

        [JsonPropertyName("creatorName")]
        public string CreatorName { get; set; }

        [JsonPropertyName("creatorEmail")]
        public string CreatorEmail { get; set; }

        [JsonPropertyName("myRole")]
        public UserRole MyRole { get; set; }

        [JsonPropertyName("canManage")]
        public bool CanManage => MyRole == UserRole.OWNER;

        [JsonPropertyName("memberCount")]
        public int MemberCount { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        [JsonPropertyName("updateAt")]
        public DateTimeOffset UpdateAt { get; set; }

        [JsonPropertyName("deletedAt")]
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
