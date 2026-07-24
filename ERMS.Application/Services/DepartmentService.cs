using ERMS.Application.Common.Exceptions;
using ERMS.Application.Common.Interfaces;
using ERMS.Application.DTOs.Departments;
using ERMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERMS.Application.Services
{
    /// <summary>Admin tarafından departman yönetimi.</summary>
    public class DepartmentService
    {
        private readonly IApplicationDbContext _context;

        public DepartmentService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<DepartmentDto>> GetAllDepartmentsAsync()
        {
            return await _context.Departments
                .OrderBy(d => d.Name)
                .Select(d => new DepartmentDto
                {
                    DepartmentId = d.DepartmentId,
                    Name = d.Name,
                    Description = d.Description,
                    UserCount = d.Users.Count
                })
                .ToListAsync();
        }

        public async Task<DepartmentDto> GetByIdAsync(int id)
        {
            var department = await _context.Departments
                .Where(d => d.DepartmentId == id)
                .Select(d => new DepartmentDto
                {
                    DepartmentId = d.DepartmentId,
                    Name = d.Name,
                    Description = d.Description,
                    UserCount = d.Users.Count
                })
                .FirstOrDefaultAsync();

            if (department == null)
                throw new NotFoundException("Departman", id);

            return department;
        }

        public async Task<DepartmentDto> CreateDepartmentAsync(SaveDepartmentDto dto)
        {
            var exists = await _context.Departments.AnyAsync(d => d.Name == dto.Name);
            if (exists)
                throw new ValidationAppException("name", "Bu isimde bir departman zaten var.");

            var department = new Department { Name = dto.Name, Description = dto.Description };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync(CancellationToken.None);

            return new DepartmentDto { DepartmentId = department.DepartmentId, Name = department.Name, Description = department.Description, UserCount = 0 };
        }

        public async Task UpdateDepartmentAsync(int id, SaveDepartmentDto dto)
        {
            var department = await _context.Departments.FirstOrDefaultAsync(d => d.DepartmentId == id);
            if (department == null)
                throw new NotFoundException("Departman", id);

            department.Name = dto.Name;
            department.Description = dto.Description;

            await _context.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteDepartmentAsync(int id)
        {
            var department = await _context.Departments.FirstOrDefaultAsync(d => d.DepartmentId == id);
            if (department == null)
                throw new NotFoundException("Departman", id);

            var hasUsers = await _context.Users.AnyAsync(u => u.DepartmentId == id);
            if (hasUsers)
                throw new BusinessRuleException("Kullanıcısı bulunan bir departman silinemez.");

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync(CancellationToken.None);
        }
    }
}
