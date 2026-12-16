namespace CooperativeManagementSystem.API.DTOs
{
    public class LoanRepaymentResponseDto
    {
        public int Id { get; set; }

        public decimal AmountPaid { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaymentReference { get; set; }
            = string.Empty;
    }
}