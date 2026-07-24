using System.ComponentModel.DataAnnotations;

namespace ERMS.Application.DTOs.Departments
{
    public class SaveDepartmentDto
    {
        [Required(ErrorMessage = "Departman adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
