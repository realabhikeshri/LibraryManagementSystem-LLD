using LibraryManagementSystem_LLD.Domain.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem_LLD.Services.Managers
{
    public class BookManager
    {
        private readonly ConcurrentDictionary<string, Book> _books = new();
        private int _copyCounter = 0;

        public void AddBook(Book book, int copies)
        {
            _books[book.ISBN] = book;

            for (int i = 0; i < copies; i++)
                book.Copies.Add(new BookCopy(++_copyCounter));
        }

        public BookCopy GetAvailableCopy(string isbn)
        {
            return _books[isbn].Copies.FirstOrDefault(c => c.Status == Domain.Enums.BookStatus.Available);
        }
    }
}
