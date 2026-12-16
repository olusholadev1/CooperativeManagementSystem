
using System;
using System.ComponentModel.DataAnnotations;

namespace CooperativeManagementSystem.API.Models

{
    public class Loan
    {
        public int Id { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;

        public int MemberId { get; set; }

        public decimal LoanAmount { get; set; }

        public decimal InterestRate { get; set; }

        public int RepaymentPeriodMonths { get; set; }

        public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Pending";

        // Navigation property: the member who applied for this loan
        public Member Member { get; set; } = null!;

        // Navigation property: repayments made towards this loan
        public ICollection<LoanRepayment> Repayments { get; set; }
            = new List<LoanRepayment>();
    }
}
