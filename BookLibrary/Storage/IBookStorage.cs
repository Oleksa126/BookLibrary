using BookLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibrary.Storage
{
    public interface IBookStorage
    {
        public void SaveBooks(string filePath, IEnumerable<Book> books);
        public IEnumerable<Book> LoadBooks(string filePath);
    }
}
