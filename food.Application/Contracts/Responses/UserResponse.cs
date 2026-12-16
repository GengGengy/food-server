using System.Text.Json.Serialization;

namespace food.Application.Contracts.Responses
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

        [JsonPropertyName("createAt")]
        public DateTimeOffset CreatedAt { get; set; }

        [JsonPropertyName("deleteAt")]
        public DateTimeOffset? DeleteAt { get; set; }
    }
}
