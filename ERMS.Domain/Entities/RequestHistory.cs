namespace ERMS.Domain.Entities
{
    /// <summary>Bir talebin durum geçişlerinin kronolojik geçmişini temsil eder.</summary>
    public class RequestHistory
    {
        public int RequestHistoryId { get; set; }

        public int RequestId { get; set; }
        public Request Request { get; set; } = null!;

        public int ChangedById { get; set; }
        public User ChangedBy { get; set; } = null!;

        public string OldStatus { get; set; } = string.Empty;
        public string NewStatus { get; set; } = string.Empty;
        public string? Note { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}
