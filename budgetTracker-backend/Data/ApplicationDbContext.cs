using BudgetWise.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgetWise.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Budget> Budgets { get; set; }
    public DbSet<Expense> Expenses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships
        modelBuilder.Entity<Budget>()
            .HasOne(b => b.User)
            .WithMany(u => u.Budgets)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Budget>()
            .HasOne(b => b.Category)
            .WithMany(c => c.Budgets)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Expense>()
            .HasOne(e => e.User)
            .WithMany(u => u.Expenses)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Expense>()
            .HasOne(e => e.Category)
            .WithMany(c => c.Expenses)
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Food & Dining", Icon = "🍔", Color = "#ef4444" },
            new Category { Id = 2, Name = "Transportation", Icon = "🚗", Color = "#3b82f6" },
            new Category { Id = 3, Name = "Shopping", Icon = "🛍️", Color = "#ec4899" },
            new Category { Id = 4, Name = "Entertainment", Icon = "🎬", Color = "#8b5cf6" },
            new Category { Id = 5, Name = "Healthcare", Icon = "🏥", Color = "#10b981" },
            new Category { Id = 6, Name = "Bills & Utilities", Icon = "💡", Color = "#f59e0b" },
            new Category { Id = 7, Name = "Education", Icon = "📚", Color = "#06b6d4" },
            new Category { Id = 8, Name = "Others", Icon = "📦", Color = "#6b7280" }
        );

        // Create unique index for budget per category per month
        modelBuilder.Entity<Budget>()
            .HasIndex(b => new { b.UserId, b.CategoryId, b.Month, b.Year })
            .IsUnique();
    }
}
