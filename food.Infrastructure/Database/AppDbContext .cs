using food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<MessageRead> MessageReads => Set<MessageRead>();
        public DbSet<Space> Spaces => Set<Space>();
        public DbSet<SpaceMember> SpaceMembers => Set<SpaceMember>();
        public DbSet<SpaceMemberNote> SpaceMemberNotes => Set<SpaceMemberNote>();
    }
}
