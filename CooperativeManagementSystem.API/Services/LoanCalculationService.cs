
using CooperativeManagementSystem.API.Interfaces;

namespace CooperativeManagementSystem.API.Services
{
    public class LoanCalculationService : ILoanCalculationService
    {
        // Calculate the total interest on a loan
        public decimal CalculateTotalInterest(
            decimal loanAmount,
            decimal interestRate,
            int repaymentPeriodMonths)
        {
            return loanAmount * (interestRate / 100m) *
                   (repaymentPeriodMonths / 12m);
        }

        // Calculate the total amount payable
        public decimal CalculateTotalAmountDue(
            decimal loanAmount,
            decimal interestRate,
            int repaymentPeriodMonths)
        {
            decimal totalInterest = CalculateTotalInterest(
                loanAmount,
                interestRate,
                repaymentPeriodMonths);

            return loanAmount + totalInterest;
        }

        // Calculate the remaining loan balance
        public decimal CalculateOutstandingBalance(
            decimal totalAmountDue,
            decimal totalPaid)
        {
            return Math.Max(0m, totalAmountDue - totalPaid);
        }
    }
}
