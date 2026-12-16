using System.ComponentModel.DataAnnotations;

namespace CooperativeManagementSystem.API.DTOs
{
    public class CreateLoanDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int MemberId { get; set; }

        [Required]
        [Range(1, 100000000)]
        public decimal LoanAmount { get; set; }

        [Required]
        [Range(0, 100)]
        public decimal InterestRate { get; set; }

        [Required]
        [Range(1, 120)]
        public int RepaymentPeriodMonths { get; set; }
    }
}