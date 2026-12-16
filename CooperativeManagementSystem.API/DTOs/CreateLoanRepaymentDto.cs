
using System.ComponentModel.DataAnnotations;

namespace CooperativeManagementSystem.API.DTOs
{
    public class CreateLoanRepaymentDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int LoanId { get; set; }

        [Required]
        [Range(1, 100000000)]
        public decimal AmountPaid { get; set; }
    }
}
