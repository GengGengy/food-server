using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.UserAndAuth
{
    public class NoCheckEmailCreateUserModel : LoginModel
    {
        [JsonPropertyName("displayName")]
        [Required(ErrorMessage = "昵称不允许为空")]
        [MaxLength(30, ErrorMessage = "昵称不允许超过30个字符")]
        public string DisplayName { get; set; }

        [JsonPropertyName("isAdmin")]
        public bool IsAdmin { get; set; } = false;
    }
}
