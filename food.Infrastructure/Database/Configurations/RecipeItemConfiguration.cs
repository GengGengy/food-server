using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Configurations
{
    public sealed class RecipeItemConfiguration : IEntityTypeConfiguration<RecipeItem>
    {
        public void Configure(EntityTypeBuilder<RecipeItem> builder)
        {
            builder.ToTable("recipe_items");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(r => r.RecipeId).HasColumnName("recipe_id");
            builder.Property(r => r.ItemId).HasColumnName("item_id");
            builder.Property(r => r.Quantity).HasColumnName("quantity");
            builder.Property(r => r.UnitId).HasColumnName("unit_id");
            builder.Property(r => r.CreatedAt).HasColumnName("created_at");
            builder.Property(r => r.DeletedAt).HasColumnName("deleted_at");
        }
    }
}
