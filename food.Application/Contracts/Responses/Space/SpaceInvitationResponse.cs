using System.Text.Json.Serialization;

namespace food.Application.Contracts.Responses.Space
{
    public sealed class SpaceInvitationResponse
    {
        [JsonPropertyName("token")]
        public string Token { get; set; } = string.Empty;

        /// <summary>规范化后的站内邀请链接路径，例如 /invitations/{token}</summary>
        [JsonPropertyName("link")]
        public string Link { get; set; } = string.Empty;

        [JsonPropertyName("spaceId")]
        public Guid SpaceId { get; set; }

        [JsonPropertyName("spaceName")]
        public string SpaceName { get; set; } = string.Empty;

        [JsonPropertyName("spaceDescription")]
        public string SpaceDescription { get; set; } = string.Empty;

        [JsonPropertyName("inviterId")]
        public Guid InviterId { get; set; }

        [JsonPropertyName("inviterName")]
        public string InviterName { get; set; } = string.Empty;

        [JsonPropertyName("inviterEmail")]
        public string InviterEmail { get; set; } = string.Empty;

        [JsonPropertyName("inviteeId")]
        public Guid InviteeId { get; set; }

        [JsonPropertyName("expiresAt")]
        public DateTimeOffset ExpiresAt { get; set; }
    }

    public sealed class SpaceInvitationResultResponse
    {
        [JsonPropertyName("spaceId")]
        public Guid SpaceId { get; set; }

        [JsonPropertyName("spaceName")]
        public string SpaceName { get; set; } = string.Empty;

        /// <summary>ACCEPTED / REJECTED</summary>
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;
    }
}
