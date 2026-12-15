using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Enum
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum UserRole
    {
        MEMBER = 0,
        ADMIN = 1,
        OWNER = 2
    }
}
