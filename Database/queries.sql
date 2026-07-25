PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS book(
  id INTEGER PRIMARY KEY,
  uuid TEXT NOT NULL UNIQUE,
  title TEXT NOT NULL,
  isbn TEXT NOT NULL,
  gender TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS author(
  id INTEGER PRIMARY KEY,
  uuid TEXT NOT NULL UNIQUE,
  fname TEXT NOT NULL,
  lname TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS book_author(
  book_id INTEGER NOT NULL,
  author_id INTEGER NOT NULL,
  FOREIGN KEY (book_id) REFERENCES book(id),
  FOREIGN KEY (author_id) REFERENCES author(id),
  PRIMARY KEY(book_id, author_id)
);
