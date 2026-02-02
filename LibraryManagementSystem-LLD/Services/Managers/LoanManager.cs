using LibraryManagementSystem_LLD.Domain.Entities;
using LibraryManagementSystem_LLD.Services.Fine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem_LLD.Services.Managers
{
    public class LoanManager
    {
        private readonly FineCalculator _fineCalculator = new();

        public Loan IssueBook(Member member, BookCopy copy)
        {
            copy.Issue();
            var loan = new Loan(copy);
            member.ActiveLoans.Add(loan);
            return loan;
        }

        public decimal ReturnBook(Member member, Loan loan)
        {
            loan.MarkReturned();
            loan.Copy.Return();
            member.ActiveLoans.Remove(loan);

            return _fineCalculator.CalculateFine(loan);
        }
    }
}
