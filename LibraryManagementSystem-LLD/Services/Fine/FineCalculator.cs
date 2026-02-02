using LibraryManagementSystem_LLD.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem_LLD.Services.Fine
{
    public class FineCalculator
    {
        private const decimal FinePerDay = 10;

        public decimal CalculateFine(Loan loan)
        {
            if (loan.ReturnedOn <= loan.DueDate)
                return 0;

            var lateDays = (loan.ReturnedOn.Value - loan.DueDate).Days;
            return lateDays * FinePerDay;
        }
    }
}
