namespace CooperativeManagementSystem.API.Models
{
    public class Transaction
    {
        public int Id { get; set; }
    public int MemberId {  get; set; }
    public string TransactionType {  get; set; } = string.Empty;
    public decimal Amount {  get; set; }
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    public string Reference { get; set; } = string.Empty;
    public string Description {  get; set; } = string.Empty;
    }
}
