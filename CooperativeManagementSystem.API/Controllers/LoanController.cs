
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using CooperativeManagementSystem.API.Data;
using CooperativeManagementSystem.API.Models;
using CooperativeManagementSystem.API.DTOs;
using CooperativeManagementSystem.API.Interfaces;
using CooperativeManagementSystem.API.Authorization;

namespace CooperativeManagementSystem.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;
        private readonly IAuthorizationService _authorizationService;
        private readonly ILogger<LoansController> _logger;
        public LoansController(
    ApplicationDbContext context,
    IAuditService auditService,
    IAuthorizationService authorizationService,
    ILogger<LoansController> logger)
        {
            _context = context;
            _auditService = auditService;
            _authorizationService = authorizationService;
            _logger = logger;
        }

        // GET: api/Loans
        [Authorize(Policy = "LoanManagement")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoanResponseDto>>> GetAllLoans()
        {
            var loans = await _context.Loans
                .AsNoTracking()
                .Select(l => new LoanResponseDto
                {
                    Id = l.Id,
                    MemberId = l.MemberId,
                    MemberName = l.Member.FirstName + " " + l.Member.LastName,
                    LoanAmount = l.LoanAmount,
                    InterestRate = l.InterestRate,
                    RepaymentPeriodMonths = l.RepaymentPeriodMonths,
                    ApplicationDate = l.ApplicationDate,
                    Status = l.Status
                })
                .ToListAsync();

            return Ok(loans);
        }

        // GET: api/Loans/status/Pending
        [Authorize(Policy = "LoanManagement")]
        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<Loan>>> GetLoansByStatus(string status)
        {
            var validStatuses = new[] { "Pending", "Approved", "Rejected" };

            if (!validStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest("Invalid loan status. Use Pending, Approved, or Rejected.");
            }

            var loans = await _context.Loans
                .AsNoTracking()
                .Where(l => l.Status.ToLower() == status.ToLower())
                .ToListAsync();

            return Ok(loans);
        }

        // GET: api/Loans/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<LoanResponseDto>> GetLoanById(int id)
        {
            var loan = await _context.Loans
                .AsNoTracking()
                .Include(l => l.Member)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (loan == null)
            {
                return NotFound("Loan not found.");
            }

            var authorizationResult =
                await _authorizationService.AuthorizeAsync(
                    User,
                    loan,
                    new SameLoanRequirement());

            if (!authorizationResult.Succeeded)
            {
                return Forbid();
            }

            var response = new LoanResponseDto
            {
                Id = loan.Id,
                MemberId = loan.MemberId,
                MemberName = loan.Member.FirstName + " " + loan.Member.LastName,
                LoanAmount = loan.LoanAmount,
                InterestRate = loan.InterestRate,
                RepaymentPeriodMonths = loan.RepaymentPeriodMonths,
                ApplicationDate = loan.ApplicationDate,
                Status = loan.Status,
                RowVersion = loan.RowVersion
            };

            return Ok(response);
        }

        // GET: api/Loans/1/statement
        [HttpGet("{id:int}/statement")]
        public async Task<ActionResult<LoanAccountStatementDto>> GetLoanAccountStatement(int id)
        {
            var loan = await _context.Loans
                .AsNoTracking()
                .Include(l => l.Member)
                .Include(l => l.Repayments)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (loan == null)
            {
                return NotFound("Loan not found.");
            }

            var authorizationResult =
                await _authorizationService.AuthorizeAsync(
                    User,
                    loan,
                    new SameLoanRequirement());

            if (!authorizationResult.Succeeded)
            {
                return Forbid();
            }

            decimal totalAmountDue = loan.LoanAmount +
                (loan.LoanAmount * loan.InterestRate / 100m);

            decimal totalPaid = loan.Repayments.Sum(r => r.AmountPaid);

            decimal outstandingBalance = Math.Max(0, totalAmountDue - totalPaid);

            var statement = new LoanAccountStatementDto
            {
                LoanId = loan.Id,
                MemberName = loan.Member.FirstName + " " + loan.Member.LastName,
                LoanAmount = loan.LoanAmount,
                InterestRate = loan.InterestRate,
                TotalAmountDue = totalAmountDue,
                TotalPaid = totalPaid,
                OutstandingBalance = outstandingBalance,
                Status = loan.Status,

                Repayments = loan.Repayments
                    .OrderBy(r => r.PaymentDate)
                    .Select(r => new LoanRepaymentResponseDto
                    {
                        Id = r.Id,
                        AmountPaid = r.AmountPaid,
                        PaymentDate = r.PaymentDate,
                        PaymentReference = r.PaymentReference
                    })
                    .ToList()
            };

            return Ok(statement);
        }

        // POST: api/Loans
        [HttpPost]
        public async Task<ActionResult<Loan>> CreateLoan(CreateLoanDto createLoanDto)
        {
            bool isMember = User.IsInRole("Member");
            bool isLoanOfficer = User.IsInRole("LoanOfficer");
            bool isAdmin = User.IsInRole("Admin");

            if (!isMember && !isLoanOfficer && !isAdmin)
            {
                return Forbid();
            }

            if (isMember)
            {
                var userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (!int.TryParse(userId, out var authenticatedUserId))
                {
                    return Forbid();
                }

                var memberId = await _context.Users
                    .Where(u => u.Id == authenticatedUserId)
                    .Select(u => u.MemberId)
                    .FirstOrDefaultAsync();

                if (!memberId.HasValue ||
                    memberId.Value != createLoanDto.MemberId)
                {
                    return Forbid();
                }
            }

            var memberExists = await _context.Members
                .AnyAsync(m => m.Id == createLoanDto.MemberId);

            if (!memberExists)
            {
                return BadRequest("The specified member does not exist.");
            }

            var loan = new Loan
            {
                MemberId = createLoanDto.MemberId,
                LoanAmount = createLoanDto.LoanAmount,
                InterestRate = createLoanDto.InterestRate,
                RepaymentPeriodMonths = createLoanDto.RepaymentPeriodMonths,
                Status = "Pending"
            };

            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetLoanById),
                new { id = loan.Id },
                loan
            );
        }


        // PUT: api/Loans/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateLoan(
            int id,
            UpdateLoanDto updateLoanDto)
        {
            var loan = await _context.Loans.FindAsync(id);

            if (loan == null)
            {
                return NotFound("Loan not found.");
            }

            var authorizationResult =
                await _authorizationService.AuthorizeAsync(
                    User,
                    loan,
                    new SameLoanRequirement());

            if (!authorizationResult.Succeeded)
            {
                return Forbid();
            }

            if (loan.Status != "Pending")
            {
                return BadRequest("Only pending loans can be updated.");
            }

            if (updateLoanDto.RowVersion == null ||
                !loan.RowVersion.SequenceEqual(updateLoanDto.RowVersion))
            {
                return Conflict("This loan has been modified by another user. Retrieve the latest version and try again.");
            }

            _context.Entry(loan)
                .Property(l => l.RowVersion)
                .OriginalValue = updateLoanDto.RowVersion;

            loan.LoanAmount = updateLoanDto.LoanAmount;
            loan.InterestRate = updateLoanDto.InterestRate;
            loan.RepaymentPeriodMonths = updateLoanDto.RepaymentPeriodMonths;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict("This loan has been modified by another user. Retrieve the latest version and try again.");
            }

            return NoContent();
        }


        // PATCH: api/Loans/1/approve
        [Authorize(Policy = "LoanApproval")]
        [HttpPatch("{id:int}/approve")]
        public async Task<IActionResult> ApproveLoan(int id)
        {
            var loan = await _context.Loans.FindAsync(id);

            if (loan == null)
            {
                return NotFound("Loan not found.");
            }

            if (loan.Status != "Pending")
            {
                return BadRequest("Only pending loans can be approved.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            loan.Status = "Approved";

            await _context.SaveChangesAsync();

            await _auditService.LogAsync(
                action: "LoanApproved",
                entityName: "Loan",
                entityId: loan.Id.ToString(),
                oldValue: "Pending",
                newValue: "Approved",
                performedBy: User.Identity?.Name ?? "System"
            );

            await transaction.CommitAsync();
            _logger.LogInformation(
    "Loan {LoanId} approved by {ApprovedBy} for amount {Amount}",
    loan.Id,
    User.Identity?.Name ?? "System",
    loan.LoanAmount);

            return Ok(new
            {
                Message = "Loan approved successfully.",
                LoanId = loan.Id,
                Status = loan.Status
            });
        }

        // PATCH: api/Loans/1/reject
        [Authorize(Policy = "LoanManagement")]
        [HttpPatch("{id:int}/reject")]
        public async Task<IActionResult> RejectLoan(int id)
        {
            var loan = await _context.Loans.FindAsync(id);

            if (loan == null)
            {
                return NotFound("Loan not found.");
            }

            if (loan.Status != "Pending")
            {
                return BadRequest("Only pending loans can be rejected.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            loan.Status = "Rejected";

            await _context.SaveChangesAsync();

            await _auditService.LogAsync(
                action: "LoanRejected",
                entityName: "Loan",
                entityId: loan.Id.ToString(),
                oldValue: "Pending",
                newValue: "Rejected",
                performedBy: User.Identity?.Name ?? "System"
            );

            await transaction.CommitAsync();

            return Ok(new
            {
                Message = "Loan rejected successfully.",
                LoanId = loan.Id,
                Status = loan.Status
            });
        }
    }
}
