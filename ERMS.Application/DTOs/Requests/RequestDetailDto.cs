using ERMS.Application.DTOs.Approvals;
using ERMS.Application.DTOs.Comments;

namespace ERMS.Application.DTOs.Requests
{
    public class RequestDetailDto
    {
        public int Id { get; set; }
        public int RequestTypeId { get; set; }
        public string Type { get; set; } = string.Empty;
        public int RequesterId { get; set; }
        public string RequesterName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? Amount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<RequestHistoryDto> History { get; set; } = new();
        public List<RequestCommentDto> Comments { get; set; } = new();
        public List<ApprovalDto> Approvals { get; set; } = new();
    }
}
