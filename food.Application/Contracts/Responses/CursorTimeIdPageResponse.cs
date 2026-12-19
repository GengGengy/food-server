using food.Application.Helper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Application.Contracts.Responses
{
    public class CursorTimeIdPageResponse<T>
    {
        public CursorTimeIdPageResponse()
        {
            Data = [];
        }

        public CursorTimeIdPageResponse(IEnumerable<T> data, DateTimeOffset? cursorTime, Guid? cursorId)
        {
            Data = data;
            Cursor = CursorCodecHelper.TimeIdEncode(cursorTime, cursorId);
        }

        [JsonPropertyName("data")]
        public IEnumerable<T> Data { get; set; }

        [JsonPropertyName("cursor")]
        public string Cursor { get; set; }
    }
}
