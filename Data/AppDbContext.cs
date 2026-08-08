using Microsoft.EntityFrameworkCore;
using PracticaSieteViernes.Models;

namespace PracticaSieteViernes.Data;

public class AppDbContext(string dbPath) : DbContext {
  private readonly string _dbPath = dbPath;
  public DbSet<Book> Books => Set<Book>();
  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
    optionsBuilder.UseSqlite($"Data Source={_dbPath}");
  }
  protected override void OnModelCreating(ModelBuilder modelBuilder) {
    modelBuilder.Entity<Book>().ToTable("book");
  }

  public void Seed() {
    // Me aseguro de que la base de datos está previamente creada
    // Database.EnsureCreated();

    if (!Books.Any()) {
      Books.Add(
        new Book {
          Title = "1984",
          Isbn = "ABC-001",
          Gender = "Política",
          Uuid = Guid.NewGuid()
        }
      );

      SaveChanges();
    }

  }
}