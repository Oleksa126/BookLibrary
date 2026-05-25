using BookLibrary.Models;
using BookLibrary.Storage;

namespace BookLibrary.Tests
{
    public class XmlBookStorageTests
    {
        [Fact]
        public void Load_ShouldReadBooksFromXml()
        {
            var storage = new XmlBookStorage();
            string filePath = Path.Combine(AppContext.BaseDirectory, "TestData", "books.xml");
            var books = storage.LoadBooks(filePath).ToList();
            Assert.Equal(5, books.Count());
            Assert.Equal("It", books[2].Title);
            Assert.Equal(1138, books[2].Pages);
        }

        [Fact]
        public void SaveAndLoad_ShouldPreserveBooks()
        {
            var storage = new XmlBookStorage();
            List<Book> booksToSave = new List<Book>
            {
                new Book("It", "Stephen King", 1138),
            };
            string filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.xml");
            storage.SaveBooks(filePath, booksToSave);

            var books = storage.LoadBooks(filePath).ToList();
            Assert.Single(books);
            Assert.Equal("It", books[0].Title);
            Assert.Equal(1138, books[0].Pages);

            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }
}