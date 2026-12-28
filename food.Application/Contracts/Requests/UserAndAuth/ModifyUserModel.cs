using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.UserAndAuth
{
    public class ModifyUserModel
    {
        [JsonPropertyName("password")]
        [MinLength(6, ErrorMessage = "密码最少6位")]
        [MaxLength(64, ErrorMessage = "密码最多64位")]
        public string? Password { get; set; }

        [JsonPropertyName("displayName")]
        [Required(ErrorMessage = "昵称不允许为空")]
        [MaxLength(30, ErrorMessage = "昵称不允许超过30个字符")]
        public string DisplayName { get; set; }

        [JsonPropertyName("allowEmail")]
        public bool? AllowEmail { get; set; }
    }
}
