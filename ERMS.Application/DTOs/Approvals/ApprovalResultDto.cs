namespace ERMS.Application.DTOs.Approvals
{
    /// <summary>Bölüm 5.5'teki API sözleşmesine uygun onay/red işlemi yanıtı.</summary>
    public class ApprovalResultDto
    {
        public int RequestId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string DecidedBy { get; set; } = string.Empty;
        public DateTime DecidedAt { get; set; }
    }
}
