using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.Space
{
    public sealed class CreateSpaceMemberModel
    {
        [JsonPropertyName("userId")]
        public Guid UserId { get; set; }
    }
}
