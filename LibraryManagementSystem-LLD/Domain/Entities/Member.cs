using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem_LLD.Domain.Entities
{
    public class Member
    {
        public int MemberId { get; }
        public string Name { get; }
        public List<Loan> ActiveLoans { get; }

        public Member(int id, string name)
        {
            MemberId = id;
            Name = name;
            ActiveLoans = new List<Loan>();
        }
    }
}
