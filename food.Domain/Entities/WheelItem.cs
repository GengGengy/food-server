using System;
using System.Collections.Generic;
using System.Text;

namespace food.Domain.Entities
{
    public class WheelItem
    {
        public Guid SpaceId { get; set; }
        public Guid DishId { get; set; }
        public int SortOrder { get; set; }
    }
}
