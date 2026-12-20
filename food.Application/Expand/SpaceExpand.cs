using food.Application.Contracts.Responses.Space;
using food.Domain.Entities;
using food.Domain.Enum;

namespace food.Application.Expand
{
    public static class SpaceExpand
    {
        public static SpaceResponse ToResponse(this Space space, Guid userId, bool isAdmin)
        {
            var role = isAdmin
                ? UserRole.OWNER
                : space.SpaceMembers?.FirstOrDefault(f => f.UserId == userId)?.Role;

            // 兜底：导航属性未加载时，创建者仍按 OWNER 处理
            if ((role is null || role == UserRole.UnKnown) && space.CreatorId == userId)
                role = UserRole.OWNER;

            return new SpaceResponse()
            {
                Id = space.Id,
                Name = space.Name,
                Description = space.Description,
                CreatorId = space.CreatorId,
                MyRole = role ?? UserRole.UnKnown,
                MemberCount = space.SpaceMembers?.Count ?? 0,
                CreatorName = space.Creator?.DisplayName ?? string.Empty,
                CreatorEmail = space.Creator?.EmailLower ?? string.Empty,
                CreatedAt = space.CreatedAt,
                DeletedAt = space.DeletedAt,
            };
        }

        public static SpaceMemberResponse ToResponse(this SpaceMember spaceMember, IEnumerable<SpaceMemberNote>? spaceMemberNotes)
        {
            var note = spaceMemberNotes?.FirstOrDefault(f => f.TargetId == spaceMember.UserId);
            return spaceMember.ToResponse(note);
        }

        public static SpaceMemberResponse ToResponse(this SpaceMember spaceMember, SpaceMemberNote? note)
        {
            return new SpaceMemberResponse()
            {
                Id = spaceMember.Id,
                UserId = spaceMember.UserId,
                Email = spaceMember.User?.EmailLower ?? string.Empty,
                DisplayName = spaceMember.User?.DisplayName ?? string.Empty,
                UserRole = spaceMember.Role,
                Note = note?.Note
            };
        }
    }
}
