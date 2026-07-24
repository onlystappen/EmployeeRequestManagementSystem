using ERMS.Application.DTOs.Common;
using ERMS.Application.DTOs.RequestTypes;
using ERMS.Application.DTOs.Requests;

namespace ERMS.Web.Models
{
    public class RequestListViewModel
    {
        public PagedResultDto<RequestListItemDto> Result { get; set; } = new();
        public List<RequestTypeDto> RequestTypes { get; set; } = new();
        public string? Status { get; set; }
        public int? TypeId { get; set; }
        public string? Search { get; set; }
        public string Title { get; set; } = "Taleplerim";
        public bool IsApprovalInbox { get; set; }
    }
}
