using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.Space
{
    /// <summary>邀请校验/接受/拒绝请求：传入消息中的邀请链接</summary>
    public sealed class InvitationLinkModel
    {
        [JsonPropertyName("link")]
        [Required(ErrorMessage = "邀请链接不能为空")]
        public string Link { get; set; } = string.Empty;
    }
}
