using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Configurations
{
    public sealed class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
    {
        public void Configure(EntityTypeBuilder<Ingredient> builder)
        {
            builder.ToTable("ingredients");
            builder.HasKey(i => i.Id);
            builder.Property(i => i.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(i => i.SpaceId).HasColumnName("space_id");
            builder.Property(i => i.Name).HasColumnName("name");
            builder.Property(i => i.Kind).HasColumnName("kind").HasColumnType("ingredient_kind");
            builder.Property(i => i.UnitId).HasColumnName("unit_id");
            builder.Property(i => i.CreatedAt).HasColumnName("created_at");
            builder.Property(i => i.DeletedAt).HasColumnName("deleted_at");
        }
    }
}
