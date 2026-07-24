namespace ERMS.Application.DTOs.Comments
{
    public class RequestCommentDto
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
