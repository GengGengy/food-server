using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.Space
{
    public sealed class ModifySpaceMemberNoteModel
    {
        [JsonPropertyName("note")]
        [MaxLength(20, ErrorMessage = "别名最多20个字")]
        public string? Note { get; set; }
    }
}
