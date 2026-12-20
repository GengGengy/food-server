using System.Net;

namespace food.Domain.Entities
{
    public class SpaceMemberNote
    {
        public Guid Id { get; set; }
        public Guid SpaceId { get; set; }
        public Space Space { get; set; }
        public Guid AuthorId { get; set; }
        public User Author { get; set; }
        public Guid TargetId { get; set; }
        public User Target { get; set; }
        public string Note { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
