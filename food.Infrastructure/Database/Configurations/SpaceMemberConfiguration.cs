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
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(s => s.SpaceId).HasColumnName("space_id");
            builder.Property(s => s.UserId).HasColumnName("user_id");
            builder.Property(s => s.Role).HasColumnName("role").HasColumnType("user_role");
            builder.Property(s => s.CreatedAt).HasColumnName("created_at");
            builder.Property(s => s.DeletedAt).HasColumnName("deleted_at");

            builder.HasOne(s => s.Space)
                .WithMany(s => s.SpaceMembers)
                .HasForeignKey(s => s.SpaceId)
                .HasPrincipalKey(s => s.Id);

            builder.HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .HasPrincipalKey(s => s.Id);

        }
    }
}
