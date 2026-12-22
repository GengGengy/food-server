using food.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Domain.Entities
{
    public class RecipeItem
    {
        public Guid Id { get; set; }
        public Guid RecipeId { get; set; }
        public Guid ItemId { get; set; }
        public decimal Quantity { get; set; }
        public Guid? UnitId { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
