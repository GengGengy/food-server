using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace food.Domain.Entities
{
    [Table("message_reads")]
    [PrimaryKey(nameof(MessageId), nameof(UserId))]

    public class MessageRead
    {
        [Column("message_id")]
        [JsonPropertyName("messageId")]
        public Guid MessageId { get; set; }

        [Column("user_id")]
        [JsonPropertyName("userId")]
        public Guid UserId { get; set; }

        [Column("read_at")]
        [JsonPropertyName("readAt")]
        public DateTimeOffset ReadAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
