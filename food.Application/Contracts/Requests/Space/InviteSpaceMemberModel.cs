using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.Space
{
    /// <summary>空间管理者邀请用户加入空间；链接有效期由前端传入的分钟数决定</summary>
    public sealed class InviteSpaceMemberModel
    {
        [JsonPropertyName("userId")]
        public Guid UserId { get; set; }

        /// <summary>邀请链接有效分钟数，默认 1 天，范围 1 分钟 ~ 30 天</summary>
        [JsonPropertyName("expireMinutes")]
        [Range(1, 43200, ErrorMessage = "邀请有效期需在 1 ~ 43200 分钟之间")]
        public int ExpireMinutes { get; set; } = 1440;
    }
}
