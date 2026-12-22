using food.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Domain.Entities
{
    public class Unit
    {
        public Guid Id { get; set; }
        public Guid SpaceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public UnitKind Kind { get; set; } = UnitKind.All;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DeletedAt { get; set; }
    }
}
