using food.Domain.Enum;

namespace food.Domain.Entities
{
    public class SpaceMember
    {
        public Guid Id { get; set; }
        public Guid SpaceId { get; set; }
        public Space Space { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
        public UserRole Role { get; set; } = UserRole.MEMBER;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
