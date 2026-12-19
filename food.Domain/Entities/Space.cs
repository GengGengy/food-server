namespace food.Domain.Entities
{
    //全部用户都有查看权限
    public class Space
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Guid CreatorId { get; set; }
        public User Creator { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DeletedAt { get; set; }

        public List<SpaceMember> SpaceMembers { get; set; }
    }
}
