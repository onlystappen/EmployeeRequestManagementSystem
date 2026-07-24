using ERMS.Application.DTOs.RequestTypes;

namespace ERMS.Web.Models
{
    public class RequestTypeAdminViewModel
    {
        public List<RequestTypeDto> RequestTypes { get; set; } = new();
        public SaveRequestTypeDto NewRequestType { get; set; } = new();
    }
}
