global using Spectre.Console;
using PracticaSieteViernes.Data;
using PracticaSieteViernes.Repositories;
using PracticaSieteViernes.Screens;
using PracticaSieteViernes.Services;

class Program {
  public static void Main(string[] args) {
    // Database database = new("Database/bookcase.db");
    AppDbContext dbContext = new("Database/bookcase.db");
    dbContext.Seed();

    BookRepository bookRepository = new(dbContext);
    BookService bookService = new(bookRepository);
    MainScreen mainScreen = new(bookService);

    mainScreen.Show();
  }
}