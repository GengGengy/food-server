using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Configurations
{
    public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("categories");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(c => c.SpaceId).HasColumnName("space_id");
            builder.Property(c => c.Name).HasColumnName("name");
            builder.Property(c => c.CreatedAt).HasColumnName("created_at");
            builder.Property(c => c.DeletedAt).HasColumnName("deleted_at");
        }
    }
}
