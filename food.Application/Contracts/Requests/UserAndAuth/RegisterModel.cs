using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.UserAndAuth
{
    public sealed class RegisterModel : LoginModel
    {
        [JsonPropertyName("displayName")]
        [Required(ErrorMessage = "昵称不允许为空")]
        [MaxLength(30, ErrorMessage = "昵称不允许超过30个字符")]
        public string DisplayName { get; set; }

        [JsonPropertyName("verificationCode")]
        [Required(ErrorMessage = "验证码不允许为空")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "验证码只能是6位字符")]
        public string VerificationCode { get; set; }
    }
}
