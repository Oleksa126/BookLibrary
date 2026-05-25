using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibrary.Models
{
    public class Book
    {
        public string Title { get; init; }
        public string Author { get; init; }
        public int Pages { get; init; }

        public Book(string title, string author, int pages)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title cannot be empty.", nameof(title));
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                throw new ArgumentException("Author cannot be empty.", nameof(author));
            }

            if (pages <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pages), "Pages must be greater than zero.");
            }

            Title = title;
            Author = author;
            Pages = pages;
        }
    }
}
