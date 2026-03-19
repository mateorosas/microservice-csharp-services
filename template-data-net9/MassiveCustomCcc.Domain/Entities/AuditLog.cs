namespace MassiveCustomCcc.Domain.Entities
{
    public class AuditLog
    {
        public string? Description { get; set; }
        public int ExecutionStatus { get; set; }
        public string? ProcessDetails { get; set; }
        public DateTime ExecutionTime { get; set; }
    }
}
