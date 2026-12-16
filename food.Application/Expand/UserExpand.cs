using food.Application.Contracts.Responses;
using food.Domain.Entities;

namespace food.Application.Expand
{
    public static class UserExpand
    {
        public static UserResponse ToResponse(this User user)
            => new()
            {
                Id = user.Id,
                Email = user.EmailLower,
                DisplayName = user.DisplayName,
                IsAdmin = user.IsAdmin,
                AllowSendEmail = user.AllowSendEmail,
                CreatedAt = user.CreatedAt,
                DeleteAt = user.DeleteAt
            };
    }
}
