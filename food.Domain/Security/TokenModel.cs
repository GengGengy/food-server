using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Security
{
    [DataContract]
    public sealed class TokenModel
    {
        [DataMember]
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [DataMember]
        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; }

    }
}
