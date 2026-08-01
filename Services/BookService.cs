using System.Security.Principal;
using PracticaSieteViernes.Models;
using PracticaSieteViernes.Repositories;

namespace PracticaSieteViernes.Services;


public class BookService(BookRepository bookRepository) {
  private readonly BookRepository _bookRepository = bookRepository;

  public List<Book> FindAll() {
    return _bookRepository.FindAll();
  }

  public int Delete(Guid uuid) {
    // Lo correcto sería validar primero si existe ese registro
    return _bookRepository.Delete(uuid);
  }

  public int Create(Guid uuid, string title, string isbn, string gender) {
    // Aquí puedo validar que ninguno de esos campos vengan vacíos
    return _bookRepository.Create(uuid, title, isbn, gender);
  }

  public int Update(Guid uuid, string title, string isbn, string gender) {
    return _bookRepository.Update(uuid, title, isbn, gender);
  }
  public bool ExistOne() {
    return _bookRepository.ExistOne();
  }

  public Book? FindOne(Guid uuid) {
    return _bookRepository.FindOne(uuid);
  }
}