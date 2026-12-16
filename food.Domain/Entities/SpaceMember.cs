using food.Domain.Enum;

namespace food.Domain.Entities
{
    public class SpaceMember
    {
        public Guid Id { get; set; }
        public Guid SpaceId { get; set; }
        public Guid UserId { get; set; }
        public UserRole Role { get; set; } = UserRole.MEMBER;
        public bool CanManage { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
