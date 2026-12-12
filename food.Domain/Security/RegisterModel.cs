using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Security
{
    public sealed class RegisterModel : LoginModel
    {

        [JsonPropertyName("displayName")]
        [Required(ErrorMessage = "昵称不允许为空")]
        [MaxLength(30, ErrorMessage = "昵称不允许超过30个字符")]
        public string DisplayName { get; set; }

        [JsonPropertyName("verificationCode")]
        [Required(ErrorMessage = "验证码不允许为空")]
        [StringLength(6, ErrorMessage = "验证码只能是6位字符")]
        public string VerificationCode { get; set; }
    }
}
