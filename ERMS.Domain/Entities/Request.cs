using ERMS.Domain.Enums;

namespace ERMS.Domain.Entities
{
    /// <summary>Bir çalışanın oluşturduğu talebi (izin, masraf, donanım, genel) temsil eder.</summary>
    public class Request
    {
        public int RequestId { get; set; }

        public int RequestTypeId { get; set; }
        public RequestType RequestType { get; set; } = null!;

        public int RequesterId { get; set; }
        public User Requester { get; set; } = null!;

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public RequestStatus Status { get; set; } = RequestStatus.Draft;
        public string Priority { get; set; } = "Normal";

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? Amount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
        public ICollection<RequestComment> Comments { get; set; } = new List<RequestComment>();
        public ICollection<RequestAttachment> Attachments { get; set; } = new List<RequestAttachment>();
        public ICollection<RequestHistory> Histories { get; set; } = new List<RequestHistory>();
    }
}
