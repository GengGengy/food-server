using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace food.Infrastructure.Database.Configurations
{
    public sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(u => u.EmailLower).HasColumnName("email_lower");
            builder.Property(u => u.PasswordHash).HasColumnName("password_hash");
            builder.Property(u => u.DisplayName).HasColumnName("display_name");
            builder.Property(u => u.IsAdmin).HasColumnName("is_admin");
            builder.Property(u => u.AllowSendEmail).HasColumnName("allow_send_email");
            builder.Property(u => u.CreatedAt).HasColumnName("created_at");
            builder.Property(u => u.DeletedAt).HasColumnName("deleted_at");
        }
    }
}
