using food.Application.Security;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Responses
{
    public sealed class UserTokenResponse : TokenModel
    {
        [JsonPropertyName("user")]
        public UserResponse User { get; set; }
    }
}
