using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem_LLD.Domain.Entities
{
    public class Loan
    {
        public BookCopy Copy { get; }
        public DateTime IssuedOn { get; }
        public DateTime DueDate { get; }
        public DateTime? ReturnedOn { get; private set; }

        public Loan(BookCopy copy)
        {
            Copy = copy;
            IssuedOn = DateTime.UtcNow;
            DueDate = IssuedOn.AddDays(14);
        }

        public void MarkReturned()
        {
            ReturnedOn = DateTime.UtcNow;
        }
    }
}
