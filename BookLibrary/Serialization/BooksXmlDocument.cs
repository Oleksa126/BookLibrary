using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace BookLibrary.Serialization
{
    [XmlRoot("books")]
    public class BooksXmlDocument
    {
        [XmlElement("book")]
        public List<BookXmlDto> Books { get; set; } = [];
    }
}
