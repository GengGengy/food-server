using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.Space
{
    public sealed class CreateSpaceModel
    {
        [JsonPropertyName("name")]
        [Required(ErrorMessage = "名称不能为空")]
        [MaxLength(40, ErrorMessage = "空间名称不能超过40个字符")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        [Required(AllowEmptyStrings = true, ErrorMessage = "描述不能为空")]
        [MaxLength(200, ErrorMessage = "空间描述不能超过200个字符")]
        public string Description { get; set; }

        [JsonPropertyName("copyFromSpaceId")]
        public Guid? CopyFromSpaceId { get; set; }
    }
}
