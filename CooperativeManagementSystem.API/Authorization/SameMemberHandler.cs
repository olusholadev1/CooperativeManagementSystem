
using System.Security.Claims;
using CooperativeManagementSystem.API.Data;
using CooperativeManagementSystem.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace CooperativeManagementSystem.API.Authorization
{
    public class SameMemberHandler
        : AuthorizationHandler<SameMemberRequirement, Member>
    {
        private readonly ApplicationDbContext _context;

        public SameMemberHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            SameMemberRequirement requirement,
            Member resource)
        {
            // Admins can access every member record
            if (context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return;
            }

            // Get the authenticated user's ID
            var userId = context.User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out var authenticatedUserId))
                return;

            // Find the authenticated user's linked MemberId
            var memberId = await _context.Users
                .Where(u => u.Id == authenticatedUserId)
                .Select(u => u.MemberId)
                .FirstOrDefaultAsync();

            // Verify ownership
            if (memberId.HasValue && memberId.Value == resource.Id)
            {
                context.Succeed(requirement);
            }
        }
    }
}
