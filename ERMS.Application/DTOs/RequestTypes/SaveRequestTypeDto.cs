using System.ComponentModel.DataAnnotations;

namespace ERMS.Application.DTOs.RequestTypes
{
    public class SaveRequestTypeDto
    {
        [Required(ErrorMessage = "Talep türü adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public bool RequiresApproval { get; set; } = true;
        public bool IsActive { get; set; } = true;
    }
}
