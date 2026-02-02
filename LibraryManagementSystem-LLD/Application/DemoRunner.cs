using LibraryManagementSystem_LLD.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem_LLD.Application
{
    public class DemoRunner
    {
        public static void Run()
        {
            var library = new Library();

            library.BookManager.AddBook(
                new Book("ISBN-1", "Clean Code", "Robert Martin"), 2);

            library.MemberManager.RegisterMember(
                new Member(1, "Abhishek"));

            var member = library.MemberManager.GetMember(1);
            var copy = library.BookManager.GetAvailableCopy("ISBN-1");

            var loan = library.LoanManager.IssueBook(member, copy);
            Console.WriteLine("Book Issued");

            Thread.Sleep(2000);

            var fine = library.LoanManager.ReturnBook(member, loan);
            Console.WriteLine($"Book Returned. Fine: Rupees {fine}");
        }
    }
}
