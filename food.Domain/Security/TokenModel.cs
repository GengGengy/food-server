using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Security
{
    public sealed class TokenModel : RefreshTokenModel
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

    }

    public class RefreshTokenModel()
    {
        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; }
    }
}
