using food.Application.Contracts.Responses.UserAndAuth;
using food.Domain.Entities;

namespace food.Application.Expand
{
    public static class UserExpand
    {
        public static UserResponse ToResponse(this User user)
            => new UserResponse()
            {
                Id = user.Id,
                Email = user.EmailLower,
                DisplayName = user.DisplayName,
                IsAdmin = user.IsAdmin,
                AllowSendEmail = user.AllowSendEmail,
                CreatedAt = user.CreatedAt,
                DeletedAt = user.DeletedAt
            };

        public static UserDirectoryItemResponse ToDirectoryItemResponse(this User user)
            => new UserDirectoryItemResponse()
            {
                Id = user.Id,
                Email = user.EmailLower,
                DisplayName = user.DisplayName,
                CreatedAt = user.CreatedAt
            };
    }
}
