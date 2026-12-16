using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests
{
    public class RefreshTokenModel
    {
        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; }
    }
}
