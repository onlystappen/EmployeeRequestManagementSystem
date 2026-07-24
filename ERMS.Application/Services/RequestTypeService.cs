using ERMS.Application.Common.Exceptions;
using ERMS.Application.Common.Interfaces;
using ERMS.Application.DTOs.RequestTypes;
using ERMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERMS.Application.Services
{
    /// <summary>US-08: Admin tarafından talep türü yönetimi.</summary>
    public class RequestTypeService
    {
        private readonly IApplicationDbContext _context;
        private readonly AuditLogService _auditLogService;

        public RequestTypeService(IApplicationDbContext context, AuditLogService auditLogService)
        {
            _context = context;
            _auditLogService = auditLogService;
        }

        public async Task<List<RequestTypeDto>> GetAllAsync(bool includeInactive)
        {
            var query = _context.RequestTypes.AsQueryable();
            if (!includeInactive) query = query.Where(rt => rt.IsActive);

            return await query
                .OrderBy(rt => rt.Name)
                .Select(rt => new RequestTypeDto
                {
                    RequestTypeId = rt.RequestTypeId,
                    Name = rt.Name,
                    Description = rt.Description,
                    RequiresApproval = rt.RequiresApproval,
                    IsActive = rt.IsActive
                })
                .ToListAsync();
        }

        public async Task<RequestTypeDto> CreateAsync(SaveRequestTypeDto dto)
        {
            var exists = await _context.RequestTypes.AnyAsync(rt => rt.Name == dto.Name);
            if (exists)
                throw new ValidationAppException("name", "Bu isimde bir talep türü zaten var.");

            var requestType = new RequestType
            {
                Name = dto.Name,
                Description = dto.Description,
                RequiresApproval = dto.RequiresApproval,
                IsActive = dto.IsActive
            };

            _context.RequestTypes.Add(requestType);
            await _context.SaveChangesAsync(CancellationToken.None);

            await _auditLogService.LogAsync(null, "RequestTypeCreated", "RequestType", requestType.RequestTypeId,
                $"Yeni talep türü oluşturuldu: '{requestType.Name}'.");

            return new RequestTypeDto
            {
                RequestTypeId = requestType.RequestTypeId,
                Name = requestType.Name,
                Description = requestType.Description,
                RequiresApproval = requestType.RequiresApproval,
                IsActive = requestType.IsActive
            };
        }

        public async Task UpdateAsync(int id, SaveRequestTypeDto dto)
        {
            var requestType = await _context.RequestTypes.FirstOrDefaultAsync(rt => rt.RequestTypeId == id);
            if (requestType == null)
                throw new NotFoundException("Talep türü", id);

            requestType.Name = dto.Name;
            requestType.Description = dto.Description;
            requestType.RequiresApproval = dto.RequiresApproval;
            requestType.IsActive = dto.IsActive;

            await _context.SaveChangesAsync(CancellationToken.None);

            await _auditLogService.LogAsync(null, "RequestTypeUpdated", "RequestType", id, $"Talep türü güncellendi: '{requestType.Name}'.");
        }

        public async Task SetActiveAsync(int id, bool isActive)
        {
            var requestType = await _context.RequestTypes.FirstOrDefaultAsync(rt => rt.RequestTypeId == id);
            if (requestType == null)
                throw new NotFoundException("Talep türü", id);

            requestType.IsActive = isActive;
            await _context.SaveChangesAsync(CancellationToken.None);

            await _auditLogService.LogAsync(null, isActive ? "RequestTypeActivated" : "RequestTypeDeactivated",
                "RequestType", id, $"Talep türü {(isActive ? "aktif" : "pasif")} yapıldı: '{requestType.Name}'.");
        }
    }
}
