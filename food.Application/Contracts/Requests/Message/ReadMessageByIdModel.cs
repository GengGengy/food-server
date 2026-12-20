using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.Message
{
    public sealed class ReadMessageByIdModel
    {
        [JsonPropertyName("messageId")]
        [Required(ErrorMessage = "消息ID不能为空")]
        [MinLength(1, ErrorMessage = "消息ID不能为空")]
        public IEnumerable<Guid> MessageId { get; set; } = Array.Empty<Guid>();
    }
}
