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
            builder.HasKey(n => n.Id);
            builder.Property(n => n.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(n => n.SpaceId).HasColumnName("space_id");
            builder.Property(n => n.AuthorId).HasColumnName("author_id");
            builder.Property(n => n.TargetId).HasColumnName("target_id");
            builder.Property(n => n.Note).HasColumnName("note");
            builder.Property(n => n.CreatedAt).HasColumnName("created_at");

            builder.HasOne(m => m.Space)
                .WithMany()
                .HasForeignKey(m => m.SpaceId)
                .HasPrincipalKey(s => s.Id);

            builder.HasOne(m => m.Author)
                .WithMany()
                .HasForeignKey(m => m.AuthorId)
                .HasPrincipalKey(u => u.Id);
        }
    }
}
