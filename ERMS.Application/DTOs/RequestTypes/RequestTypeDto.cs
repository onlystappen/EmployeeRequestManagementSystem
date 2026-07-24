namespace ERMS.Application.DTOs.RequestTypes
{
    public class RequestTypeDto
    {
        public int RequestTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool RequiresApproval { get; set; }
        public bool IsActive { get; set; }
    }
}
