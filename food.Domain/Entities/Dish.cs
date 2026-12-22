using System;
using System.Collections.Generic;
using System.Text;

namespace food.Domain.Entities
{
    public class Dish
    {
        public Guid Id { get; set; }
        public Guid SpaceId { get; set; }
        public Guid CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string[] Tags { get; set; } = Array.Empty<string>();
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
