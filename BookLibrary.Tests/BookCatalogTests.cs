using BookLibrary.Models;
using BookLibrary.Services;
using BookLibrary.Storage;

namespace BookLibrary.Tests
{
    public class BookCatalogTests
    {
        [Fact]
        public void Add_ShouldAddBook()
        {
            BookCatalog catalog = new BookCatalog(new XmlBookStorage());

            catalog.AddBook(new Book("It", "Stephen King", 1138));

            var books = catalog.GetAllBooks();
            Assert.Single(books);
            Assert.Equal("It", books.First().Title);
        }


        [Theory]
        [InlineData("Shin")]
        public void SearchByTitle_ShouldFindByPartialTitle(string query)
        {
            BookCatalog catalog = new BookCatalog(new XmlBookStorage());

            catalog.AddBook(new Book("The Shining", "Stephen King", 1138));
            var books = catalog.SearchBooksByTitle(query);
            Assert.Single(books);
            Assert.Equal("The Shining", books.First().Title);
        }

        [Theory]
        [InlineData("it")]
        [InlineData("IT")]
        public void SearchByTitle_ShouldIgnoreCase(string query)
        {
            BookCatalog catalog = new BookCatalog(new XmlBookStorage());
            catalog.AddBook(new Book("It", "Stephen King", 1138));
            var books = catalog.SearchBooksByTitle(query);
            Assert.Single(books);
            Assert.Equal("It", books.First().Title);
        }

        [Fact]
        public void Sort_ShouldOrderByAuthorThenTitle()
        {
            BookCatalog catalog = new BookCatalog(new XmlBookStorage());
            catalog.AddBook(new Book("The Shining", "Stephen King", 447));
            catalog.AddBook(new Book("It", "Stephen King", 1138));
            catalog.AddBook(new Book("The Hobbit", "J.R.R. Tolkien", 310));

            var books = catalog.GetSortedByAuthorThenTitle().ToList();
            Assert.Equal(3, books.Count);
            Assert.Equal("The Hobbit", books[0].Title);
            Assert.Equal("It", books[1].Title);
            Assert.Equal("The Shining", books[2].Title);
        }
    }
}
