
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;
using CooperativeManagementSystem.API.Data;
using CooperativeManagementSystem.API.Models;
using CooperativeManagementSystem.API.DTOs;
using CooperativeManagementSystem.API.Interfaces;

namespace CooperativeManagementSystem.API.Controllers
{
    [Authorize(Policy = "RepaymentManagement")]
    [ApiController]
    [Route("api/[controller]")]
    public class LoanRepaymentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILoanCalculationService _loanCalculationService;
        private readonly IAuditService _auditService;
        private readonly ILogger<LoanRepaymentsController> _logger;

        public LoanRepaymentsController(
    ApplicationDbContext context,
    ILoanCalculationService loanCalculationService,
    IAuditService auditService,
    ILogger<LoanRepaymentsController> logger)
        {
            _context = context;
            _loanCalculationService = loanCalculationService;
            _auditService = auditService;
            _logger = logger;
        }
        // GET: api/LoanRepayments
        [HttpGet]
        public async Task<IActionResult> GetAllRepayments()
        {
            var repayments = await _context.LoanRepayments
                .AsNoTracking()
                .ToListAsync();

            return Ok(repayments);
        }

        // GET: api/LoanRepayments/loan/1
        [HttpGet("loan/{loanId:int}")]
        public async Task<IActionResult> GetRepaymentsByLoan(int loanId)
        {
            var loanExists = await _context.Loans
                .AnyAsync(l => l.Id == loanId);

            if (!loanExists)
                return NotFound("Loan not found.");

            var repayments = await _context.LoanRepayments
                .Where(r => r.LoanId == loanId)
                .AsNoTracking()
                .ToListAsync();

            return Ok(repayments);
        }

        // POST: api/LoanRepayments
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateRepayment(
            [FromBody] CreateLoanRepaymentDto repaymentDto,
            [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey)
        {
            // STEP 1: Validate idempotency key
            idempotencyKey = idempotencyKey?.Trim();

            if (string.IsNullOrWhiteSpace(idempotencyKey))
                return BadRequest(
                    "The Idempotency-Key request header is required.");

            if (idempotencyKey.Length > 450)
                return BadRequest(
                    "The Idempotency-Key cannot exceed 450 characters.");

            // STEP 2: Check whether this request was already processed
            var existingResult = await FindExistingRepaymentAsync(
                idempotencyKey,
                repaymentDto);

            if (existingResult != null)
                return existingResult;

            // STEP 3: Start database transaction
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            LoanRepayment? repayment = null;

            try
            {
                // STEP 4: Retrieve loan and previous repayments
                var loan = await _context.Loans
                    .Include(l => l.Repayments)
                    .FirstOrDefaultAsync(
                        l => l.Id == repaymentDto.LoanId);

                if (loan == null)
                    return NotFound("Loan not found.");

                // STEP 5: Ensure loan is approved
                if (loan.Status != "Approved")
                    return BadRequest(
                        "Repayment can only be made on approved loans.");

                // STEP 6: Validate payment amount
                if (repaymentDto.AmountPaid <= 0)
                    return BadRequest(
                        "Payment must be greater than zero.");

                // STEP 7: Calculate total amount due
                decimal totalAmountDue =
                    _loanCalculationService.CalculateTotalAmountDue(
                        loan.LoanAmount,
                        loan.InterestRate,
                        loan.RepaymentPeriodMonths);

                // STEP 8: Calculate previous repayments
                decimal totalPaid =
                    loan.Repayments.Sum(r => r.AmountPaid);

                // STEP 9: Calculate outstanding balance
                decimal outstandingBalance =
                    _loanCalculationService.CalculateOutstandingBalance(
                        totalAmountDue,
                        totalPaid);

                if (outstandingBalance <= 0)
                    return BadRequest(
                        "This loan has already been fully repaid.");

                decimal previousTotalPaid = totalPaid;
                decimal previousOutstandingBalance = outstandingBalance;

                // STEP 10: Prevent overpayment
                if (repaymentDto.AmountPaid > outstandingBalance)
                    return BadRequest(
                        $"Payment exceeds outstanding balance of {outstandingBalance:N2}.");

                // STEP 11: Create repayment record
                repayment = new LoanRepayment
                {
                    LoanId = loan.Id,
                    AmountPaid = repaymentDto.AmountPaid,
                    PaymentDate = DateTime.UtcNow,
                    PaymentReference = Guid.NewGuid().ToString(),
                    IdempotencyKey = idempotencyKey
                };

                await _context.LoanRepayments.AddAsync(repayment);

                // STEP 12: Update repayment totals
                totalPaid += repayment.AmountPaid;

                // STEP 13: Recalculate outstanding balance
                outstandingBalance =
                    _loanCalculationService.CalculateOutstandingBalance(
                        totalAmountDue,
                        totalPaid);

                // STEP 14: Complete loan if fully repaid
                if (outstandingBalance <= 0)
                    loan.Status = "Completed";

                // STEP 15: Force loan update to check RowVersion
                _context.Entry(loan)
                    .Property(l => l.Status)
                    .IsModified = true;

                // STEP 16: Save repayment and loan together
                await _context.SaveChangesAsync();

                // STEP 17: Record repayment in audit log
                await _auditService.LogAsync(
                    action: "LoanRepaymentRecorded",
                    entityName: "LoanRepayment",
                    entityId: repayment.Id.ToString(),
                    oldValue: $"TotalPaid={previousTotalPaid}; OutstandingBalance={previousOutstandingBalance}",
                    newValue: $"AmountPaid={repayment.AmountPaid}; TotalPaid={totalPaid}; OutstandingBalance={outstandingBalance}; LoanStatus={loan.Status}",
                    performedBy: User.Identity?.Name ?? "System"
                );

                // STEP 18: Commit transaction
                await transaction.CommitAsync();
                _logger.LogInformation(
    "Repayment {RepaymentId} recorded for Loan {LoanId}. Amount: {AmountPaid}. ProcessedBy: {ProcessedBy}",
    repayment.Id,
    loan.Id,
    repayment.AmountPaid,
    User.Identity?.Name ?? "System");

                // STEP 19: Return response
                return Ok(new
                {
                    Message = "Repayment recorded successfully.",
                    RepaymentId = repayment.Id,
                    LoanId = loan.Id,
                    AmountPaid = repayment.AmountPaid,
                    TotalAmountDue = totalAmountDue,
                    TotalPaid = totalPaid,
                    OutstandingBalance = outstandingBalance,
                    LoanStatus = loan.Status
                });
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();

                _logger.LogWarning(
                    "Repayment concurrency conflict for Loan {LoanId}. ProcessedBy: {ProcessedBy}",
                    repaymentDto.LoanId,
                    User.Identity?.Name ?? "System");

                return Conflict(
                    "This loan was modified by another request. Please retrieve the latest loan balance and try again.");
            }
            catch (DbUpdateException exception)
            {
                await transaction.RollbackAsync();

                // Remove failed repayment from EF Core tracking
                if (repayment != null)
                    _context.Entry(repayment).State = EntityState.Detached;

                // SQL Server errors 2601 and 2627 indicate duplicate keys
                if (exception.GetBaseException() is SqlException sqlException
                    && (sqlException.Number == 2601 ||
                        sqlException.Number == 2627))
                {
                    var duplicateResult =
                        await FindExistingRepaymentAsync(
                            idempotencyKey,
                            repaymentDto);

                    if (duplicateResult != null)
                        return duplicateResult;
                }
                _logger.LogError(
    exception,
    "Database error while processing repayment for Loan {LoanId}. ProcessedBy: {ProcessedBy}",
    repaymentDto.LoanId,
    User.Identity?.Name ?? "System");
                throw;
            }
        }

        // Check whether an idempotency key already belongs to a repayment
        private async Task<IActionResult?> FindExistingRepaymentAsync(
            string idempotencyKey,
            CreateLoanRepaymentDto repaymentDto)
        {
            var existingRepayment = await _context.LoanRepayments
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    r => r.IdempotencyKey == idempotencyKey);

            if (existingRepayment == null)
                return null;

            // Prevent using the same key for a different payment
            if (existingRepayment.LoanId != repaymentDto.LoanId ||
                existingRepayment.AmountPaid != repaymentDto.AmountPaid)
            {
                return Conflict(
                    "This Idempotency-Key has already been used for a different payment.");
            }

            // Return the original repayment
            return Ok(new
            {
                Message = "This payment request has already been processed.",
                RepaymentId = existingRepayment.Id,
                LoanId = existingRepayment.LoanId,
                AmountPaid = existingRepayment.AmountPaid,
                PaymentDate = existingRepayment.PaymentDate,
                PaymentReference = existingRepayment.PaymentReference,
                IdempotencyKey = existingRepayment.IdempotencyKey
            });
        }
    }
}
