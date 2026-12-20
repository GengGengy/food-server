using food.Application.Contracts.Responses.Space;
using food.Application.Contracts.Responses.UserAndAuth;
using food.Domain.Entities;
using food.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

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

        public static SpaceMemberResponse ToResponse(this SpaceMember spaceMember, IEnumerable<SpaceMemberNote> spaceMemberNotes)
        {
            return new SpaceMemberResponse()
            {
                Id = spaceMember.Id,
                Email = spaceMember.User.EmailLower,
                DisplayName = spaceMember.User.DisplayName,
                UserRole = spaceMember.Role,
                Note = spaceMemberNotes?.FirstOrDefault(f => f.TargetId == spaceMember.UserId)?.Note
            };
        }
    }
}
