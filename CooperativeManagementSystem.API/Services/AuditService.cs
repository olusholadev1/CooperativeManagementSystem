using CooperativeManagementSystem.API.Data;
using CooperativeManagementSystem.API.Interfaces;
using CooperativeManagementSystem.API.Models;

namespace CooperativeManagementSystem.API.Services
{
    public class AuditService : IAuditService
    {
        private readonly ApplicationDbContext _context;

        public AuditService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(
            string action,
            string entityName,
            string entityId,
            string? oldValue = null,
            string? newValue = null,
            string? performedBy = null)
        {
            var auditLog = new AuditLog
            {
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                OldValue = oldValue,
                NewValue = newValue,
                PerformedBy = performedBy,
                PerformedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(auditLog);

            await _context.SaveChangesAsync();
        }
    }
}