using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace food.Infrastructure.Database.Configurations
{
    public sealed class SpaceMemberNoteConfiguration : IEntityTypeConfiguration<SpaceMemberNote>
    {
        public void Configure(EntityTypeBuilder<SpaceMemberNote> builder)
        {
            builder.ToTable("space_member_notes");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(s => s.SpaceId).HasColumnName("space_id");
            builder.Property(s => s.AuthorId).HasColumnName("author_id");
            builder.Property(s => s.TargetId).HasColumnName("target_id");
            builder.Property(s => s.Note).HasColumnName("note");
            builder.Property(s => s.CreatedAt).HasColumnName("created_at");

            builder.HasOne(s => s.Space)
                .WithMany()
                .HasForeignKey(s => s.SpaceId)
                .HasPrincipalKey(s => s.Id);

            builder.HasOne(s => s.Author)
                .WithMany()
                .HasForeignKey(s => s.AuthorId)
                .HasPrincipalKey(u => u.Id);
        }
    }
}
