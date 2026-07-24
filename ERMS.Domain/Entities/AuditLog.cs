namespace ERMS.Domain.Entities
{
    /// <summary>Sistemdeki önemli işlemlerin genel denetim (audit) kaydını temsil eder.</summary>
    public class AuditLog
    {
        public int AuditLogId { get; set; }
        public int? UserId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public int EntityId { get; set; }
        public string Details { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
