using LibraryManagementSystem_LLD.Services.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem_LLD.Application
{
    public class Library
    {
        public BookManager BookManager { get; } = new();
        public MemberManager MemberManager { get; } = new();
        public LoanManager LoanManager { get; } = new();
    }
}
