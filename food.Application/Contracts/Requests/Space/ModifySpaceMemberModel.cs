using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.Space
{
    public sealed class ModifySpaceMemberModel
    {
        [JsonPropertyName("canManage")]
        [Required]
        public bool CanManage { get; set; }

        [JsonPropertyName("note")]
        public string Note { get; set; }
    }
}
