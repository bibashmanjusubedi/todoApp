
using Microsoft.EntityFrameworkCore;
using BookTodoAPI.Models;

namespace BookTodoAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options
    ) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Book> Books { get; set; }

    public DbSet<Todo> Todos { get; set; }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder
    )
    {
        base.OnModelCreating(modelBuilder);

        // Unique Email

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // User -> Todos (One to Many)

        modelBuilder.Entity<Todo>()
            .HasOne(t => t.User)
            .WithMany(u => u.Todos)
            .HasForeignKey(t => t.UserId);

        // Book -> Todos (One to Many)

        modelBuilder.Entity<Todo>()
            .HasOne(t => t.Book)
            .WithMany(b => b.Todos)
            .HasForeignKey(t => t.BookId);
    }
}