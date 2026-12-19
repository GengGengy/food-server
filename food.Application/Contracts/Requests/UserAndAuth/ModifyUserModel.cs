using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.UserAndAuth
{
    public class ModifyUserModel
    {
        [JsonPropertyName("password")]
        public string? Password { get; set; }

        [JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        [JsonPropertyName("allowEmail")]
        public bool? AllowEmail { get; set; }
    }
}
