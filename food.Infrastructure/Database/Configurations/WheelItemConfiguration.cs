using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Configurations
{
    public sealed class WheelItemConfiguration : IEntityTypeConfiguration<WheelItem>
    {
        public void Configure(EntityTypeBuilder<WheelItem> builder)
        {
            builder.ToTable("wheel_items");
            builder.HasKey(d => new { d.SpaceId, d.DishId });
            builder.Property(d => d.SpaceId).HasColumnName("space_id");
            builder.Property(d => d.DishId).HasColumnName("dish_id");
            builder.Property(d => d.SortOrder).HasColumnName("sort_order");
        }
    }
}
