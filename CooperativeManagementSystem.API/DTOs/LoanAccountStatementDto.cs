namespace CooperativeManagementSystem.API.DTOs
{
    public class LoanAccountStatementDto
    {
        public int LoanId { get; set; }

        public string MemberName { get; set; } = string.Empty;

        public decimal LoanAmount { get; set; }

        public decimal InterestRate { get; set; }

        public decimal TotalAmountDue { get; set; }

        public decimal TotalPaid { get; set; }

        public decimal OutstandingBalance { get; set; }

        public string Status { get; set; } = string.Empty;

        public List<LoanRepaymentResponseDto> Repayments { get; set; }
            = new List<LoanRepaymentResponseDto>();
    }
}