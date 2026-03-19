using MassiveCustomCcc.Domain.Entities;

namespace MassiveCustomCcc.Domain.Interfaces
{
    public interface ILoggerWriter
    {
        Task InsertLogEntryAsync(AuditLog auditLog);
    }
}
