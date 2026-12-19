using System.Text.Json.Serialization;

namespace food.Application.Contracts.Responses.UserAndAuth
{
    public sealed class UserResponse
    {
        [JsonPropertyName("userId")]
        public Guid Id { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("displayName")]
        public string DisplayName { get; set; } = string.Empty;

        [JsonPropertyName("isAdmin")]
        public bool IsAdmin { get; set; }

        [JsonPropertyName("allowSendEmail")]
        public bool AllowSendEmail { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        [JsonPropertyName("deletedAt")]
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
