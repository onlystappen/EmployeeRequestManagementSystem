using ERMS.Application.Common.Exceptions;
using ERMS.Application.Common.Interfaces;
using ERMS.Application.DTOs.Users;
using Microsoft.EntityFrameworkCore;

namespace ERMS.Application.Services
{
    /// <summary>Admin tarafından kullanıcı yönetimi (Bölüm 2.2).</summary>
    public class UserService
    {
        private readonly IApplicationDbContext _context;
        private readonly AuditLogService _auditLogService;

        public UserService(IApplicationDbContext context, AuditLogService auditLogService)
        {
            _context = context;
            _auditLogService = auditLogService;
        }

        private static UserDto MapDto(Domain.Entities.User u) => new()
        {
            UserId = u.UserId,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email,
            Role = u.Role.ToString(),
            DepartmentId = u.DepartmentId,
            DepartmentName = u.Department?.Name,
            ManagerId = u.ManagerId,
            ManagerName = u.Manager != null ? u.Manager.FullName : null,
            IsActive = u.IsActive
        };

        public async Task<List<UserDto>> GetAllAsync(int? departmentId, string? role)
        {
            var query = _context.Users.Include(u => u.Department).Include(u => u.Manager).AsQueryable();

            if (departmentId.HasValue)
                query = query.Where(u => u.DepartmentId == departmentId.Value);

            if (!string.IsNullOrWhiteSpace(role) && Enum.TryParse<Domain.Enums.Role>(role, true, out var roleEnum))
                query = query.Where(u => u.Role == roleEnum);

            var users = await query.OrderBy(u => u.FirstName).ToListAsync();
            return users.Select(MapDto).ToList();
        }

        public async Task<UserDto> GetByIdAsync(int id)
        {
            var user = await _context.Users.Include(u => u.Department).Include(u => u.Manager)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
                throw new NotFoundException("Kullanıcı", id);

            return MapDto(user);
        }

        public async Task UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
            if (user == null)
                throw new NotFoundException("Kullanıcı", id);

            if (dto.ManagerId == id)
                throw new ValidationAppException("managerId", "Bir kullanıcı kendi yöneticisi olamaz.");

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Role = Enum.IsDefined(typeof(Domain.Enums.Role), dto.Role) ? (Domain.Enums.Role)dto.Role : user.Role;
            user.DepartmentId = dto.DepartmentId;
            user.ManagerId = dto.ManagerId;
            user.IsActive = dto.IsActive;

            await _context.SaveChangesAsync(CancellationToken.None);

            await _auditLogService.LogAsync(null, "UserUpdated", "User", id, $"Kullanıcı güncellendi: '{user.Email}'.");
        }
    }
}
