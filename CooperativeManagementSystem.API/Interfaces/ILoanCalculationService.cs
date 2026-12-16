
namespace CooperativeManagementSystem.API.Interfaces
{
    public interface ILoanCalculationService
    {
        decimal CalculateTotalInterest(
            decimal loanAmount,
            decimal interestRate,
            int repaymentPeriodMonths);

        decimal CalculateTotalAmountDue(
            decimal loanAmount,
            decimal interestRate,
            int repaymentPeriodMonths);

        decimal CalculateOutstandingBalance(
            decimal totalAmountDue,
            decimal totalPaid);
    }
}
