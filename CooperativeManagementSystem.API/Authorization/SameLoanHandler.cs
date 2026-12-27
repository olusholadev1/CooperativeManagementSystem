using System.Security.Claims;
using CooperativeManagementSystem.API.Data;
using CooperativeManagementSystem.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace CooperativeManagementSystem.API.Authorization
{
    public class SameLoanHandler
        : AuthorizationHandler<SameLoanRequirement, Loan>
    {
        private readonly ApplicationDbContext _context;

        public SameLoanHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            SameLoanRequirement requirement,
            Loan resource)
        {
            // Admins and Loan Officers can access every loan
            if (context.User.IsInRole("Admin") ||
                context.User.IsInRole("LoanOfficer"))
            {
                context.Succeed(requirement);
                return;
            }

            // Get the authenticated user's ID
            var userId = context.User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out var authenticatedUserId))
                return;

            // Find the MemberId linked to this user
            var memberId = await _context.Users
                .Where(u => u.Id == authenticatedUserId)
                .Select(u => u.MemberId)
                .FirstOrDefaultAsync();

            // Check whether the loan belongs to this member
            if (memberId.HasValue &&
                memberId.Value == resource.MemberId)
            {
                context.Succeed(requirement);
            }
        }
    }
}