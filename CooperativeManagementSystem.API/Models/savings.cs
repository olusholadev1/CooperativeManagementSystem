namespace CooperativeManagementSystem.API.Models
{
    public class Savings
    {
        public int Id {  get; set; }
    public int MemberId {  get; set; }
    public decimal Amount {  get; set; }
    public DateTime DateDeposited {  get; set; } = DateTime.UtcNow;
    }
}
