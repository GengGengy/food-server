using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.UserAndAuth
{
    public class EmailModel
    {
        [JsonPropertyName("email")]
        [Required(ErrorMessage = "邮箱不能为空")]
        [EmailAddress(ErrorMessage = "邮箱格式不正确")]
        public string Email { get; set; }
    }
}
