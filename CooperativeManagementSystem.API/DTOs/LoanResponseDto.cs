
namespace CooperativeManagementSystem.API.DTOs
{
    public class LoanResponseDto
    {
        public int Id { get; set; }

        public int MemberId { get; set; }

        public string MemberName { get; set; } = string.Empty;

        public decimal LoanAmount { get; set; }

        public decimal InterestRate { get; set; }

        public int RepaymentPeriodMonths { get; set; }

        public DateTime ApplicationDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public byte[] RowVersion { get; set; } = null!;
    }
}
