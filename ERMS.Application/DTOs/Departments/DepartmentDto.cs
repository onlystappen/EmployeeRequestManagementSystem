namespace ERMS.Application.DTOs.Departments
{
    public class DepartmentDto
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int UserCount { get; set; }
    }
}
