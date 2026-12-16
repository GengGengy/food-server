namespace food.Domain.Entities
{
    public class SpaceMemberNote
    {
        public Guid Id { get; set; }
        public Guid SpaceId { get; set; }
        public Guid AuthorId { get; set; }
        public Guid TargetId { get; set; }
        public string Note { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
