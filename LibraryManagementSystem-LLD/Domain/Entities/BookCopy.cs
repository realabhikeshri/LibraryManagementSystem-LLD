using LibraryManagementSystem_LLD.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem_LLD.Domain.Entities
{
    public class BookCopy
    {
        public int CopyId { get; }
        public BookStatus Status { get; private set; }

        public BookCopy(int copyId)
        {
            CopyId = copyId;
            Status = BookStatus.Available;
        }

        public void Issue() => Status = BookStatus.Issued;
        public void Return() => Status = BookStatus.Available;
    }
}
