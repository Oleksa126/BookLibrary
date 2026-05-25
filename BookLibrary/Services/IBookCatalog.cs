using BookLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibrary.Services
{
    public interface IBookCatalog
    {
        public void LoadBooks(string filePath);
        public void SaveBooks(string filePath);
        public void AddBook(Book book);
        public IEnumerable<Book> SearchBooksByTitle(string query);
        public IEnumerable<Book> GetSortedByAuthorThenTitle();
        public IEnumerable<Book> GetAllBooks();
    }
}
