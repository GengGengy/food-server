using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.UserAndAuth
{
    public class LoginModel : EmailModel
    {
        [JsonPropertyName("password")]
        [Required(ErrorMessage = "密码不能为空")]
        [MinLength(6, ErrorMessage = "密码最少6位")]
        public string Password { get; set; }
    }
}
