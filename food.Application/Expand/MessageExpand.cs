using food.Application.Contracts.Responses.Message;
using food.Domain.Entities;

namespace food.Application.Expand
{
    public static class MessageExpand
    {
        public static MessageResponse ToResponse(this Message message)
            => new MessageResponse()
            {
                Id = message.Id,
                Creator = message.CreatedBy,
                CreatorName = message.Creator?.DisplayName ?? string.Empty,
                CreatorEmail = message.Creator?.EmailLower ?? string.Empty,
                Title = message.Title,
                Body = message.Body,
                Link = message.Link,
                CreatedAt = message.CreatedAt,
                ReadAt = message.ReadAt
            };
    }
}
