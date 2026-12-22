using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Configurations
{
    public sealed class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
    {
        public void Configure(EntityTypeBuilder<Recipe> builder)
        {
            builder.ToTable("recipes");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(r => r.SpaceId).HasColumnName("space_id");
            builder.Property(r => r.DishId).HasColumnName("dish_id");
            builder.Property(r => r.Title).HasColumnName("title");
            builder.Property(r => r.Note).HasColumnName("note");
            builder.Property(r => r.Steps).HasColumnName("steps");
            builder.Property(r => r.Minutes).HasColumnName("minutes");
            builder.Property(r => r.Servings).HasColumnName("servings");
            builder.Property(r => r.CreatedAt).HasColumnName("created_at");
            builder.Property(r => r.DeletedAt).HasColumnName("deleted_at");
        }
    }
}
