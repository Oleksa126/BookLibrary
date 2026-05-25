using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace BookLibrary.Serialization
{
    public class BookXmlDto
    {
        [XmlElement("title")]
        public string Title { get; set; } = string.Empty;

        [XmlElement("author")]
        public string Author { get; set; } = string.Empty;

        [XmlElement("pages")]
        public int Pages { get; set; } = 0;

        public BookXmlDto()
        {
        }

        public BookXmlDto(string title, string author, int pages)
        {
            Title = title;
            Author = author;
            Pages = pages;
        }
    }
}
