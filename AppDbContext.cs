using DynamicWebAppMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace DynamicWebAppMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<TodoItem> TodoItems => Set<TodoItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Basit index: Username benzersiz olsun (demo için)
            modelBuilder.Entity<User>()
                        .HasIndex(u => u.Username)
                        .IsUnique();

            // İlişki: User 1 - n TodoItems
            modelBuilder.Entity<TodoItem>()
                        .HasOne(t => t.User)
                        .WithMany()                // basit demo: ICollection<User.Todos> tanımlamadık
                        .HasForeignKey(t => t.UserId)
                        .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
