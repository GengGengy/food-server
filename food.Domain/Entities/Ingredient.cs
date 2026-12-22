using food.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Domain.Entities
{
    public class Ingredient
    {
        public Guid Id { get; set; }
        public Guid SpaceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public IngredientKind Kind { get; set; }
        public Guid? UnitId { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
