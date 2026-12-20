using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.Space
{
    public sealed class ModifySpaceModel
    {
        [JsonPropertyName("name")]
        [MaxLength(40, ErrorMessage = "空间名称不能超过40个字符")]
        public string? Name { get; set; }

        [JsonPropertyName("description")]
        [MaxLength(200, ErrorMessage = "空间描述不能超过200个字符")]
        public string? Description { get; set; }
    }
}
