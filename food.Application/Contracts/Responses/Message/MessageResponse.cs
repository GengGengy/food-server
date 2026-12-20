using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Responses.Message
{
    public sealed class MessageResponse
    {
        [JsonPropertyName("messageId")]
        public Guid Id { get; set; }
        [JsonPropertyName("creatorId")]
        public Guid Creator { get; set; }
        [JsonPropertyName("creatorName")]
        public string CreatorName { get; set; }
        [JsonPropertyName("creatorEmail")]
        public string CreatorEmail { get; set; }
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;
        [JsonPropertyName("body")]
        public string Body { get; set; } = string.Empty;
        [JsonPropertyName("link")]
        public string Link { get; set; } = string.Empty;
        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        [JsonPropertyName("readAt")]
        public DateTimeOffset? ReadAt { get; set; }
    }
}
