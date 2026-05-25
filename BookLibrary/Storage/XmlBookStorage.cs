using BookLibrary.Models;
using BookLibrary.Serialization;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace BookLibrary.Storage
{
    public class XmlBookStorage : IBookStorage
    {
        public IEnumerable<Book> LoadBooks(string filePath)
        {
            var serializer = new XmlSerializer(typeof(BooksXmlDocument));

            using var stream = File.OpenRead(filePath);

            var booksXmlDocument = serializer.Deserialize(stream) as BooksXmlDocument;

            var result = new List<Book>();

            booksXmlDocument.Books.ForEach(dto =>
            {
                result.Add(new Book(dto.Title, dto.Author, dto.Pages));
            });

            return result;
        }

        public void SaveBooks(string filePath, IEnumerable<Book> books)
        {
            var serializer = new XmlSerializer(typeof(BooksXmlDocument));

            var settings = new XmlWriterSettings
            {
                Indent = true,
                Encoding = Encoding.UTF8
            };

            using var writer = XmlWriter.Create(filePath, settings);

            BooksXmlDocument booksXmlDocument = new BooksXmlDocument
            {
                Books = new List<BookXmlDto>()
            };

            foreach (var book in books)
            {
                booksXmlDocument.Books.Add(new BookXmlDto(book.Title, book.Author, book.Pages));
            }
            ;

            serializer.Serialize(writer, booksXmlDocument);
        }
    }
}
