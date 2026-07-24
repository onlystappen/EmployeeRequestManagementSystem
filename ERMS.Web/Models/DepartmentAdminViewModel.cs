using ERMS.Application.DTOs.Departments;

namespace ERMS.Web.Models
{
    public class DepartmentAdminViewModel
    {
        public List<DepartmentDto> Departments { get; set; } = new();
        public SaveDepartmentDto NewDepartment { get; set; } = new();
    }
}
