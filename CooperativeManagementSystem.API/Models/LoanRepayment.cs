
using System;

namespace CooperativeManagementSystem.API.Models
{
    public class LoanRepayment
    {
        public int Id { get; set; }

        public int LoanId { get; set; }

        public decimal AmountPaid { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public string PaymentReference { get; set; } = string.Empty;

        // Prevents the same payment request from being processed twice
        public string IdempotencyKey { get; set; } = string.Empty;

        // Navigation property: the loan this repayment belongs to
        public Loan Loan { get; set; } = null!;
    }
}
