using food.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Domain.Entities
{
    public class Recipe
    {
        public Guid Id { get; set; }
        public Guid SpaceId { get; set; }
        public Guid DishId { get; set; }
        public string Title { get; set; }
        public string Note { get; set; }
        public string Steps { get; set; }
        public int Minutes { get; set; }
        public int Servings { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
