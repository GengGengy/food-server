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
        /// <summary>链接过期时间；无链接或未设置有效期时为空</summary>
        [JsonPropertyName("linkExpiresAt")]
        public DateTimeOffset? LinkExpiresAt { get; set; }
        /// <summary>链接是否已过期（仅对有有效期的链接判定）</summary>
        [JsonPropertyName("linkExpired")]
        public bool LinkExpired { get; set; }
        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        [JsonPropertyName("readAt")]
        public DateTimeOffset? ReadAt { get; set; }
    }
}
