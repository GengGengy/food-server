using food.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Responses.Space
{
    public sealed class SpaceMemberResponse
    {
        [JsonPropertyName("spaceMemberId")]
        public Guid Id { get; set; }

        [JsonPropertyName("userId")]
        public Guid UserId { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("displayName")]
        public string DisplayName { get; set; }

        [JsonPropertyName("role")]
        public UserRole UserRole { get; set; }

        [JsonPropertyName("canManage")]
        public bool CanManage => UserRole == UserRole.OWNER;

        [JsonPropertyName("note")]
        public string Note { get; set; }
    }
}
