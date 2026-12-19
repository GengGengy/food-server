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
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("copyFromSpaceId")]
        public Guid? CopyFromSpaceId { get; set; }
    }
}
