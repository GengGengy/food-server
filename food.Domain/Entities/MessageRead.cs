namespace food.Domain.Entities
{
    public class MessageRead
    {
        public Guid MessageId { get; set; }
        public Guid UserId { get; set; }
        public DateTimeOffset ReadAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
