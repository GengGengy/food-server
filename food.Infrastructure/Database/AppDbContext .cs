using food.Domain.Entities;
using food.Domain.Enum;
using Microsoft.EntityFrameworkCore;

namespace food.Infrastructure.Database
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<Space> Spaces => Set<Space>();
        public DbSet<SpaceMember> SpaceMembers => Set<SpaceMember>();
        public DbSet<SpaceMemberNote> SpaceMemberNotes => Set<SpaceMemberNote>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Dish> Dishes => Set<Dish>();
        public DbSet<Ingredient> Ingredients => Set<Ingredient>();
        public DbSet<Recipe> Recipes => Set<Recipe>();
        public DbSet<RecipeItem> RecipeItems => Set<RecipeItem>();
        public DbSet<Unit> Units => Set<Unit>();
        public DbSet<WheelItem> WheelItems => Set<WheelItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
