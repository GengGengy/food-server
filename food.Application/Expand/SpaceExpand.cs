using food.Application.Contracts.Responses.Space;
using food.Application.Contracts.Responses.UserAndAuth;
using food.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Expand
{
    public static class SpaceExpand
    {
        public static SpaceResponse ToResponse(this Space space)
            => new SpaceResponse()
            {
                Id = space.Id,
                Name = space.Name,
                Description = space.Description,
                CreatorId = space.Creator.Id,
                CreatorName = space.Creator.DisplayName,
                CreatorEmail = space.Creator.EmailLower,
                CreatedAt = space.CreatedAt,
                UpdateAt = space.UpdatedAt,
                DeletedAt = space.DeletedAt,
            };

        public static SpaceDetailResponse ToDetailResponse(this Space space, Guid userId, bool isAdmin)
            => new SpaceDetailResponse()
            {
                Id = space.Id,
                MyRole = isAdmin ? Domain.Enum.UserRole.OWNER : space.SpaceMembers?.FirstOrDefault(f => f.UserId == userId)?.Role,
                MemberCount = space.SpaceMembers?.Count ?? 0,
                CreatorId = space.Creator.Id,
                CreatorName = space.Creator.DisplayName,
                CreatorEmail = space.Creator.EmailLower,
                DeletedAt = space.DeletedAt,
            };
    }
}
