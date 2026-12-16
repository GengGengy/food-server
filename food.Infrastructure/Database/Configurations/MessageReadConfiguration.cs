using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace food.Infrastructure.Database.Configurations
{
    public sealed class MessageReadConfiguration : IEntityTypeConfiguration<MessageRead>
    {
        public void Configure(EntityTypeBuilder<MessageRead> builder)
        {
            builder.ToTable("message_reads");
            builder.HasKey(m => new { m.MessageId, m.UserId });
            builder.Property(m => m.MessageId).HasColumnName("message_id");
            builder.Property(m => m.UserId).HasColumnName("user_id");
            builder.Property(m => m.ReadAt).HasColumnName("read_at");
        }
    }
}
