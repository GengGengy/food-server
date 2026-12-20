using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Requests.Space
{
    public sealed class ModifySpaceMemberPermissionModel
    {
        [JsonPropertyName("canManage")]
        [Required(ErrorMessage = "请指定是否可管理空间")]
        public bool? CanManage { get; set; }
    }
}
