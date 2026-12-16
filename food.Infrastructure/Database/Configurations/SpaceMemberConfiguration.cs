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
            builder.Property(m => m.Id).HasColumnName("id");
            builder.Property(m => m.SpaceId).HasColumnName("space_id");
            builder.Property(m => m.UserId).HasColumnName("user_id");
            builder.Property(m => m.Role).HasColumnName("role").HasColumnType("user_role");
            builder.Property(m => m.CanManage).HasColumnName("can_manage");
            builder.Property(m => m.CreatedAt).HasColumnName("created_at");
        }
    }
}
