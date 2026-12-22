using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.Configurations
{
    public sealed class UnitConfiguration : IEntityTypeConfiguration<Unit>
    {
        public void Configure(EntityTypeBuilder<Unit> builder)
        {
            builder.ToTable("units");
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(u => u.SpaceId).HasColumnName("space_id");
            builder.Property(u => u.Name).HasColumnName("name");
            builder.Property(u => u.Kind).HasColumnName("kind").HasColumnType("unit_kind");
            builder.Property(u => u.CreatedAt).HasColumnName("created_at");
            builder.Property(u => u.DeletedAt).HasColumnName("deleted_at");
        }
    }
}