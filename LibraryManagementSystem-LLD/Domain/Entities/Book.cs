using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem_LLD.Domain.Entities
{
    public class Book
    {
        public string ISBN { get; }
        public string Title { get; }
        public string Author { get; }

        public List<BookCopy> Copies { get; }

        public Book(string isbn, string title, string author)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            Copies = new List<BookCopy>();
        }
    }
}
