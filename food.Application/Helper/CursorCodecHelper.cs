using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Helper
{
    public static class CursorCodecHelper
    {
        public static string TimeIdEncode(DateTimeOffset? createTime, Guid? id)
        {
            var raw = $"{(createTime.HasValue? createTime.Value.UtcTicks : string.Empty)}|{(id.HasValue ? id.Value : string.Empty)}";
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(raw))
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
        }

        public static (DateTimeOffset? createTime, Guid? id) TimeIdDecode(string? cursor)
        {
            if (string.IsNullOrWhiteSpace(cursor)) return default;

            DateTimeOffset? createTime = default;
            Guid? id = default;

            var base64 = cursor
                .Replace('-', '+')
                .Replace('_', '/');

            var mod = base64.Length % 4;
            if (mod == 2) base64 += "==";
            else if (mod == 3) base64 += "=";
            else if (mod == 1) return default;

            var raw = Encoding.UTF8.GetString(Convert.FromBase64String(base64));
            
            var parts = raw.Split('|');
            var utcTickStr = parts.FirstOrDefault();
            var idStr = parts.LastOrDefault();
            if (long.TryParse(utcTickStr, out var utcTicks)) createTime = new DateTimeOffset(utcTicks, TimeSpan.Zero);
            if (Guid.TryParse(idStr, out var guid)) id = guid;

            return (createTime, id);

        }
    }
}
