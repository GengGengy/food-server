using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Responses
{
    public sealed class UserDirectoryItemResponse
    {
        [JsonPropertyName("userId")]
        public Guid Id { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("displayName")]
        public string DisplayName { get; set; } = string.Empty;

        [JsonPropertyName("createAt")]
        public DateTimeOffset CreatedAt { get; set; }

    }
}
