using PracticaSieteViernes.Data;
using PracticaSieteViernes.Models;

namespace PracticaSieteViernes.Repositories;

public class BookRepository(AppDbContext dbContext) {
  private readonly AppDbContext _dbContext = dbContext;

  public List<Book> FindAll() {
    List<Book> books = _dbContext.Books.ToList();
    return books;
  }

  public int Delete(Guid uuid) {

    var book = FindOne(uuid);

    if (book is null) return 0;

    _dbContext.Books.Remove(book);
    _dbContext.SaveChanges();

    return 1;
  }

  public int Create(Guid uuid, string title, string isbn, string gender) {
    Book book = new() { Uuid = uuid, Title = title, Isbn = isbn, Gender = gender };
    _dbContext.Books.Add(book);

    return _dbContext.SaveChanges();
  }

  public int Update(Guid uuid, string title, string isbn, string gender) {
    var book = FindOne(uuid);

    if (book is null) return 0;

    book.Title = title;
    book.Isbn = isbn;
    book.Gender = gender;

    return _dbContext.SaveChanges();
  }

  public Book? FindOne(Guid uuid) {
    var book = _dbContext.Books.FirstOrDefault(b => b.Uuid == uuid);
    return book;
  }

  public bool ExistOne() {
    return _dbContext.Books.Any();
  }

}