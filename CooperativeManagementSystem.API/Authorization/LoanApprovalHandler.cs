
using Microsoft.AspNetCore.Authorization;

namespace CooperativeManagementSystem.API.Authorization;

public class LoanApprovalHandler
    : AuthorizationHandler<LoanApprovalRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        LoanApprovalRequirement requirement)
    {
        if (context.User.IsInRole("LoanOfficer") ||
            context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
