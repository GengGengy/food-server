using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace food.Infrastructure.Database.Configurations
{
    public sealed class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.ToTable("messages");
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(m => m.Scope).HasColumnName("scope");
            builder.Property(m => m.SpaceId).HasColumnName("space_id");
            builder.Property(m => m.UserId).HasColumnName("user_id");
            builder.Property(m => m.Title).HasColumnName("title");
            builder.Property(m => m.Body).HasColumnName("body");
            builder.Property(m => m.Link).HasColumnName("link");
            builder.Property(m => m.CreatedBy).HasColumnName("created_by");
            builder.Property(m => m.CreatedAt).HasColumnName("created_at");
        }
    }
}
