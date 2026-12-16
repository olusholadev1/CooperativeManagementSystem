namespace CooperativeManagementSystem.API.Models
{
    public class Withdrawal
    {
        public int Id { get; set; }
    public int MemberId {  get; set; }
    public decimal Amount {  get; set; }
    public DateTime WithdrawalDate {  get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Pending";
    public string Description { get; set; } = string.Empty;
    }
}
