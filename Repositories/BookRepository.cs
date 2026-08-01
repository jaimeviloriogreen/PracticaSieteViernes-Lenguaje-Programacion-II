using PracticaSieteViernes.Data;
using PracticaSieteViernes.Models;

namespace PracticaSieteViernes.Repositories;

public class BookRepository(Database database) {
  private readonly Database _database = database;

  public List<Book> FindAll() {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = @"
      SELECT uuid, title, isbn, gender FROM book ORDER BY title DESC;
    ";

    List<Book> books = [];

    using var reader = command.ExecuteReader();

    while (reader.Read()) {
      books.Add(
        new Book() {
          Uuid = reader.GetGuid(0),
          Title = reader.GetString(1),
          Isbn = reader.GetString(2),
          Gender = reader.GetString(3)
        }
      );
    }

    return books;

  }

  public int Delete(Guid uuid) {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = @"
      DELETE FROM book WHERE uuid = @uuid;
    ";

    command.Parameters.AddWithValue("@uuid", uuid.ToString());

    int rowsDeleted = command.ExecuteNonQuery();
    return rowsDeleted;
  }

  public int Create(Guid uuid, string title, string isbn, string gender) {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = @"
      INSERT INTO
        book(uuid, title, isbn, gender)
      VALUES
        (@uuid, @title, @isbn, @gender);
    ";
    command.Parameters.AddWithValue("@uuid", uuid.ToString());
    command.Parameters.AddWithValue("@title", title);
    command.Parameters.AddWithValue("@isbn", isbn);
    command.Parameters.AddWithValue("@gender", gender);


    int rowsCreated = command.ExecuteNonQuery();
    return rowsCreated;
  }

  public int Update(Guid uuid, string title, string isbn, string gender) {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = @"
      UPDATE book SET
        title = @title,
        isbn = @isbn,
        gender = @gender
      WHERE uuid = @uuid;
    ";

    command.Parameters.AddWithValue("@uuid", uuid.ToString());
    command.Parameters.AddWithValue("@title", title);
    command.Parameters.AddWithValue("@isbn", isbn);
    command.Parameters.AddWithValue("@gender", gender);

    int rowsUpdated = command.ExecuteNonQuery();
    return rowsUpdated;
  }

  public bool ExistOne() {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = @"
      SELECT EXISTS(SELECT * FROM book);
    ";

    bool exists = Convert.ToBoolean(command.ExecuteScalar());

    return exists;
  }

  public Book? FindOne(Guid uuid) {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = @"
      SELECT uuid, title, gender, isbn FROM book WHERE uuid = @uuid;
    ";

    command.Parameters.AddWithValue("@uuid", uuid.ToString());

    var reader = command.ExecuteReader();

    if (reader.Read()) {
      return new Book {
        Uuid = reader.GetGuid(0),
        Title = reader.GetString(1),
        Gender = reader.GetString(2),
        Isbn = reader.GetString(3)
      };
    }
    return null;
  }

}