
namespace CooperativeManagementSystem.API.Interfaces
{
    public interface IAuditService
    {
        Task LogAsync(
            string action,
            string entityName,
            string entityId,
            string? oldValue = null,
            string? newValue = null,
            string? performedBy = null
        );
    }
}
