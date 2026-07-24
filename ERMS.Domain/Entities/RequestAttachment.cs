namespace ERMS.Domain.Entities
{
    /// <summary>Bir talebe eklenen dosya ekini temsil eder.</summary>
    public class RequestAttachment
    {
        public int RequestAttachmentId { get; set; }

        public int RequestId { get; set; }
        public Request Request { get; set; } = null!;

        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public int FileSize { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
