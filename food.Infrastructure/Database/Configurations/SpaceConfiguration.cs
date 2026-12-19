using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace food.Infrastructure.Database.Configurations
{
    public sealed class SpaceConfiguration : IEntityTypeConfiguration<Space>
    {
        public void Configure(EntityTypeBuilder<Space> builder)
        {
            builder.ToTable("spaces");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(s => s.Name).HasColumnName("name");
            builder.Property(s => s.Description).HasColumnName("description");
            builder.Property(s => s.CreatorId).HasColumnName("creator_id");
            builder.Property(s => s.CreatedAt).HasColumnName("created_at");
            builder.Property(s => s.UpdatedAt).HasColumnName("updated_at");
            builder.Property(s => s.DeletedAt).HasColumnName("deleted_at");

            builder.HasOne(s => s.Creator)
                .WithMany()
                .HasForeignKey(s => s.CreatorId)
                .HasPrincipalKey(u => u.Id);
        }
    }
}
