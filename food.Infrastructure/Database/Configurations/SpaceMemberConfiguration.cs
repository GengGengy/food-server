using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace food.Infrastructure.Database.Configurations
{
    public sealed class SpaceMemberConfiguration : IEntityTypeConfiguration<SpaceMember>
    {
        public void Configure(EntityTypeBuilder<SpaceMember> builder)
        {
            builder.ToTable("space_members");
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(m => m.SpaceId).HasColumnName("space_id");
            builder.Property(m => m.UserId).HasColumnName("user_id");
            builder.Property(m => m.Role).HasColumnName("role").HasColumnType("user_role");
            builder.Property(m => m.CreatedAt).HasColumnName("created_at");
            builder.Property(m => m.DeletedAt).HasColumnName("deleted_at");

            builder.HasOne(m => m.Space)
                .WithMany(s => s.SpaceMembers)
                .HasForeignKey(m => m.SpaceId)
                .HasPrincipalKey(s => s.Id);

            builder.HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .HasPrincipalKey(u => u.Id);

        }
    }
}
