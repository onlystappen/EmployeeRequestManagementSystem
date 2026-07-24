using ERMS.Domain.Enums;

namespace ERMS.Domain.Entities
{
    /// <summary>Sistemdeki bir kullanıcıyı (çalışan, yönetici veya admin) temsil eder.</summary>
    public class User
    {
        public int UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public Role Role { get; set; }
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        /// <summary>Bu kullanıcının bağlı olduğu yönetici (self-reference). Yöneticisi yoksa null.</summary>
        public int? ManagerId { get; set; }
        public User? Manager { get; set; }

        public ICollection<User> DirectReports { get; set; } = new List<User>();
        public ICollection<Request> Requests { get; set; } = new List<Request>();

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
