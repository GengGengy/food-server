namespace food.Domain.Entities
{
    public class Message
    {
        public Guid Id { get; set; }
        public string Scope { get; set; } = string.Empty;
        public Guid? SpaceId { get; set; }
        public Guid? UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public Guid? CreatedBy { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
