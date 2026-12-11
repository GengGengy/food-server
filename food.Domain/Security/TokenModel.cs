using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Security
{
    [DataContract]
    public sealed class TokenModel : RefreshTokenModel
    {
        [DataMember]
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

    }

    [DataContract]
    public class RefreshTokenModel()
    {
        [DataMember]
        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; }
    }
}
