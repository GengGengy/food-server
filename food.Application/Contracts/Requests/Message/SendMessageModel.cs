using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.Message
{
    public sealed class SendMessageModel
    {
        /// <summary>指定人员发送（与 allUser / spaceIds 互斥）</summary>
        [JsonPropertyName("userIds")]
        public IEnumerable<Guid>? UserIds { get; set; }

        /// <summary>指定空间发送（与 allUser / userIds 互斥）</summary>
        [JsonPropertyName("spaceIds")]
        public IEnumerable<Guid>? SpaceIds { get; set; }

        /// <summary>是否发送给全部人员（优先级最高，与 spaceIds / userIds 互斥）</summary>
        [JsonPropertyName("allUser")]
        public bool AllUser { get; set; }

        [JsonPropertyName("title")]
        [Required(ErrorMessage = "消息标题不能为空")]
        [MaxLength(100, ErrorMessage = "消息标题最多100字")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("body")]
        [MaxLength(2000, ErrorMessage = "消息内容最多2000字")]
        public string Body { get; set; } = string.Empty;

        [JsonPropertyName("link")]
        [MaxLength(500, ErrorMessage = "跳转链接最多500字")]
        public string Link { get; set; } = string.Empty;

        /// <summary>跳转链接有效期（分钟）；包含链接时必填，1 分钟至 30 天</summary>
        [JsonPropertyName("linkExpireMinutes")]
        public int? LinkExpireMinutes { get; set; }
    }
}
