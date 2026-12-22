using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Configurations
{
    public sealed class DishConfiguration : IEntityTypeConfiguration<Dish>
    {
        public void Configure(EntityTypeBuilder<Dish> builder)
        {
            builder.ToTable("dishes");
            builder.HasKey(d => d.Id);
            builder.Property(d => d.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(d => d.SpaceId).HasColumnName("space_id");
            builder.Property(d => d.CategoryId).HasColumnName("category_id");
            builder.Property(d => d.Name).HasColumnName("name");
            builder.Property(d => d.Description).HasColumnName("description");
            builder.Property(d => d.Tags).HasColumnName("tags");
            builder.Property(d => d.CreatedAt).HasColumnName("created_at");
            builder.Property(d => d.DeletedAt).HasColumnName("deleted_at");
        }
    }
}
