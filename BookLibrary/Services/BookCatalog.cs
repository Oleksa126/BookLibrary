using BookLibrary.Models;
using BookLibrary.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibrary.Services
{
    public class BookCatalog : IBookCatalog
    {
        private readonly List<Book> _books;
        private readonly IBookStorage _storage;

        public BookCatalog(IBookStorage storage)
        {
            _storage = storage;
            _books = new List<Book>();
        }

        public void AddBook(Book book)
        {
            _books.Add(book);
        }

        public IEnumerable<Book> GetSortedByAuthorThenTitle()
        {
            return _books
                .OrderBy(x => x.Author, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.Title, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public void LoadBooks(string filePath)
        {
            _books.AddRange(_storage.LoadBooks(filePath));
        }

        public void SaveBooks(string filePath)
        {
            _storage.SaveBooks(filePath, _books);
        }

        public IEnumerable<Book> SearchBooksByTitle(string query)
        {
            return _books
                .Where(x => x.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public IEnumerable<Book> GetAllBooks()
        {
            return _books.ToList();
        }
    }
}
