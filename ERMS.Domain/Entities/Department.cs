namespace ERMS.Domain.Entities
{
    /// <summary>Şirket içindeki bir departmanı temsil eder.</summary>
    public class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
