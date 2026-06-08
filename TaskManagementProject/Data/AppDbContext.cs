using Microsoft.EntityFrameworkCore;
using TaskManagementProject.Models;

namespace TaskManagementProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<TodoTask> TodoTasks { get; set; }
        public DbSet<Note> Notes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Kişisel" },
                new Category { Id = 2, Name = "İş" },
                new Category { Id = 3, Name = "Okul" }
            );

           
            // Bir kategori silindiğinde o kategoriye ait tasklerin silinmesini engellemek için Restrict kuralını koyuyoruz.
            modelBuilder.Entity<TodoTask>()
                .HasOne(t => t.Category)
                .WithMany(c => c.TodoTasks)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}