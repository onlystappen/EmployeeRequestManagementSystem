using System.ComponentModel.DataAnnotations;

namespace ERMS.Application.DTOs.Comments
{
    public class CreateCommentDto
    {
        [Required(ErrorMessage = "Yorum içeriği zorunludur.")]
        public string Content { get; set; } = string.Empty;
    }
}
