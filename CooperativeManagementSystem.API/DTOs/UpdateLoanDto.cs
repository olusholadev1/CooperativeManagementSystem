
using System.ComponentModel.DataAnnotations;

namespace CooperativeManagementSystem.API.DTOs
{
    public class UpdateLoanDto
    {
        [Range(1, 100000000)]
        public decimal LoanAmount { get; set; }

        [Range(0, 100)]
        public decimal InterestRate { get; set; }

        [Range(1, 120)]
        public int RepaymentPeriodMonths { get; set; }
        public byte[] RowVersion { get; set; } = null!;
    }
}
