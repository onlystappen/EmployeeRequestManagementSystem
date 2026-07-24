using ERMS.Application.Common.Exceptions;
using ERMS.Application.Common.Interfaces;
using ERMS.Application.DTOs.Approvals;
using ERMS.Application.DTOs.Comments;
using ERMS.Application.DTOs.Common;
using ERMS.Application.DTOs.Requests;
using ERMS.Domain.Entities;
using ERMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ERMS.Application.Services
{
    /// <summary>Talep yaşam döngüsü (oluşturma, taslak, güncelleme, iptal, listeleme) iş kurallarını yönetir.</summary>
    public class RequestService
    {
        private readonly IApplicationDbContext _context;
        private readonly AuditLogService _auditLogService;

        public RequestService(IApplicationDbContext context, AuditLogService auditLogService)
        {
            _context = context;
            _auditLogService = auditLogService;
        }

        private static void ValidateDates(DateTime? start, DateTime? end)
        {
            if (start.HasValue && end.HasValue && end.Value < start.Value)
                throw new ValidationAppException("endDate", "Bitiş tarihi başlangıçtan önce olamaz.");
        }

        /// <summary>Talebin görünürlüğünü role göre kısıtlayan sorgu tabanını oluşturur.</summary>
        private IQueryable<Request> GetVisibleRequestsQuery(int userId, Role role)
        {
            var query = _context.Requests
                .Include(r => r.RequestType)
                .Include(r => r.Requester)
                .AsQueryable();

            return role switch
            {
                Role.Admin => query,
                Role.Manager => query.Where(r => r.RequesterId == userId || r.Requester.ManagerId == userId),
                _ => query.Where(r => r.RequesterId == userId)
            };
        }

        /// <summary>US-04: Talepleri filtreleme, arama ve sayfalama ile listeler (role göre kısıtlı).</summary>
        public async Task<PagedResultDto<RequestListItemDto>> GetRequestsAsync(
            int userId, Role role, string? status, int? typeId, string? search, int page, int pageSize)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize is < 1 or > 100 ? 10 : pageSize;

            var query = GetVisibleRequestsQuery(userId, role);

            if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<RequestStatus>(status, true, out var statusEnum))
                query = query.Where(r => r.Status == statusEnum);

            if (typeId.HasValue)
                query = query.Where(r => r.RequestTypeId == typeId.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(r => r.Title.Contains(search));

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new RequestListItemDto
                {
                    Id = r.RequestId,
                    Title = r.Title,
                    Type = r.RequestType.Name,
                    Status = r.Status.ToString(),
                    Priority = r.Priority,
                    RequesterName = r.Requester.FirstName + " " + r.Requester.LastName,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return new PagedResultDto<RequestListItemDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = items
            };
        }

        /// <summary>US-07: Talep detayını; onay/geçmiş/yorum bilgileriyle birlikte döner.</summary>
        public async Task<RequestDetailDto> GetRequestByIdAsync(int requestId, int userId, Role role)
        {
            var request = await _context.Requests
                .Include(r => r.RequestType)
                .Include(r => r.Requester)
                .Include(r => r.Histories).ThenInclude(h => h.ChangedBy)
                .Include(r => r.Comments).ThenInclude(c => c.Author)
                .Include(r => r.Approvals).ThenInclude(a => a.Approver)
                .FirstOrDefaultAsync(r => r.RequestId == requestId);

            if (request == null)
                throw new NotFoundException("Talep", requestId);

            EnsureCanView(request, userId, role);

            return MapToDetailDto(request);
        }

        private static void EnsureCanView(Request request, int userId, Role role)
        {
            if (role == Role.Admin) return;
            if (request.RequesterId == userId) return;
            if (role == Role.Manager && request.Requester.ManagerId == userId) return;
            throw new ForbiddenAccessException("Bu talebi görüntüleme yetkiniz yok.");
        }

        private static RequestDetailDto MapToDetailDto(Request r) => new()
        {
            Id = r.RequestId,
            RequestTypeId = r.RequestTypeId,
            Type = r.RequestType.Name,
            RequesterId = r.RequesterId,
            RequesterName = r.Requester.FullName,
            Title = r.Title,
            Description = r.Description,
            Status = r.Status.ToString(),
            Priority = r.Priority,
            StartDate = r.StartDate,
            EndDate = r.EndDate,
            Amount = r.Amount,
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt,
            History = r.Histories.OrderBy(h => h.ChangedAt).Select(h => new RequestHistoryDto
            {
                OldStatus = h.OldStatus,
                NewStatus = h.NewStatus,
                Note = h.Note,
                ChangedByName = h.ChangedBy.FullName,
                ChangedAt = h.ChangedAt
            }).ToList(),
            Comments = r.Comments.OrderBy(c => c.CreatedAt).Select(c => new RequestCommentDto
            {
                Id = c.RequestCommentId,
                RequestId = c.RequestId,
                AuthorName = c.Author.FullName,
                Content = c.Content,
                CreatedAt = c.CreatedAt
            }).ToList(),
            Approvals = r.Approvals.OrderBy(a => a.DecidedAt).Select(a => new ApprovalDto
            {
                ApprovalId = a.ApprovalId,
                RequestId = a.RequestId,
                ApproverId = a.ApproverId,
                ApproverName = a.Approver.FullName,
                Decision = a.Decision,
                Comment = a.Comment,
                DecidedAt = a.DecidedAt
            }).ToList()
        };

        /// <summary>US-02 / US-03: Yeni talep oluşturur; taslak olarak ya da doğrudan gönderilerek kaydedilebilir.</summary>
        public async Task<RequestDetailDto> CreateRequestAsync(int userId, CreateRequestDto dto)
        {
            var requestType = await _context.RequestTypes
                .FirstOrDefaultAsync(rt => rt.RequestTypeId == dto.RequestTypeId);

            if (requestType == null)
                throw new ValidationAppException("requestTypeId", "Geçersiz talep türü.");

            if (!requestType.IsActive)
                throw new ValidationAppException("requestTypeId", "Bu talep türü artık kullanılamıyor.");

            ValidateDates(dto.StartDate, dto.EndDate);

            var status = dto.SaveAsDraft
                ? RequestStatus.Draft
                : (requestType.RequiresApproval ? RequestStatus.Pending : RequestStatus.Approved);

            var request = new Request
            {
                RequestTypeId = dto.RequestTypeId,
                RequesterId = userId,
                Title = dto.Title,
                Description = dto.Description,
                Priority = string.IsNullOrWhiteSpace(dto.Priority) ? "Normal" : dto.Priority,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Amount = dto.Amount,
                Status = status,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Requests.Add(request);
            await _context.SaveChangesAsync(CancellationToken.None);

            _context.RequestHistories.Add(new RequestHistory
            {
                RequestId = request.RequestId,
                ChangedById = userId,
                OldStatus = "-",
                NewStatus = status.ToString(),
                Note = dto.SaveAsDraft ? "Talep taslak olarak oluşturuldu." : "Talep oluşturuldu ve gönderildi.",
                ChangedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync(CancellationToken.None);

            await _auditLogService.LogAsync(userId, "RequestCreated", "Request", request.RequestId,
                $"Yeni talep oluşturuldu: '{request.Title}' (Durum: {status}).");

            // Role.Admin, yeni oluşturulan talebi görüntüleme kısıtlamasını atlamak için kullanılır (sahibi zaten erişebilir).
            return await GetRequestByIdAsync(request.RequestId, userId, Role.Admin);
        }

        /// <summary>US-03: Sadece talebin sahibi olan kullanıcı kendi taslağını düzenleyebilir; düzenleme sırasında gönderilebilir de.</summary>
        public async Task<RequestDetailDto> UpdateRequestAsync(int requestId, int userId, UpdateRequestDto dto)
        {
            var request = await _context.Requests
                .Include(r => r.RequestType)
                .FirstOrDefaultAsync(r => r.RequestId == requestId);

            if (request == null)
                throw new NotFoundException("Talep", requestId);

            if (request.RequesterId != userId)
                throw new ForbiddenAccessException("Yalnızca kendi talebinizi düzenleyebilirsiniz.");

            if (request.Status != RequestStatus.Draft)
                throw new BusinessRuleException("Yalnızca taslak durumundaki talepler düzenlenebilir.");

            var requestType = await _context.RequestTypes.FirstOrDefaultAsync(rt => rt.RequestTypeId == dto.RequestTypeId);
            if (requestType == null || !requestType.IsActive)
                throw new ValidationAppException("requestTypeId", "Geçersiz veya pasif talep türü.");

            ValidateDates(dto.StartDate, dto.EndDate);

            var oldStatus = request.Status;

            request.RequestTypeId = dto.RequestTypeId;
            request.Title = dto.Title;
            request.Description = dto.Description;
            request.Priority = string.IsNullOrWhiteSpace(dto.Priority) ? "Normal" : dto.Priority;
            request.StartDate = dto.StartDate;
            request.EndDate = dto.EndDate;
            request.Amount = dto.Amount;
            request.UpdatedAt = DateTime.UtcNow;

            request.Status = dto.SaveAsDraft
                ? RequestStatus.Draft
                : (requestType.RequiresApproval ? RequestStatus.Pending : RequestStatus.Approved);

            await _context.SaveChangesAsync(CancellationToken.None);

            if (oldStatus != request.Status)
            {
                _context.RequestHistories.Add(new RequestHistory
                {
                    RequestId = request.RequestId,
                    ChangedById = userId,
                    OldStatus = oldStatus.ToString(),
                    NewStatus = request.Status.ToString(),
                    Note = dto.SaveAsDraft ? "Taslak güncellendi." : "Taslak gönderildi.",
                    ChangedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync(CancellationToken.None);
            }

            await _auditLogService.LogAsync(userId, "RequestUpdated", "Request", request.RequestId,
                $"Talep güncellendi: '{request.Title}'.");

            return await GetRequestByIdAsync(request.RequestId, userId, Role.Admin);
        }

        /// <summary>US-05: Bekleyen ya da taslak durumundaki talep sahibi tarafından iptal edilebilir.</summary>
        public async Task CancelRequestAsync(int requestId, int userId)
        {
            var request = await _context.Requests.FirstOrDefaultAsync(r => r.RequestId == requestId);
            if (request == null)
                throw new NotFoundException("Talep", requestId);

            if (request.RequesterId != userId)
                throw new ForbiddenAccessException("Yalnızca kendi talebinizi iptal edebilirsiniz.");

            if (request.Status is not (RequestStatus.Pending or RequestStatus.Draft))
                throw new BusinessRuleException("Yalnızca beklemede veya taslak durumundaki talepler iptal edilebilir.");

            var oldStatus = request.Status;
            request.Status = RequestStatus.Cancelled;
            request.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(CancellationToken.None);

            _context.RequestHistories.Add(new RequestHistory
            {
                RequestId = request.RequestId,
                ChangedById = userId,
                OldStatus = oldStatus.ToString(),
                NewStatus = RequestStatus.Cancelled.ToString(),
                Note = "Talep sahibi tarafından iptal edildi.",
                ChangedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync(CancellationToken.None);

            await _auditLogService.LogAsync(userId, "RequestCancelled", "Request", request.RequestId,
                $"Talep iptal edildi: '{request.Title}'.");
        }

        /// <summary>Yalnızca Admin tarafından kullanılan sert silme işlemi.</summary>
        public async Task DeleteRequestAsync(int requestId)
        {
            var request = await _context.Requests.FirstOrDefaultAsync(r => r.RequestId == requestId);
            if (request == null)
                throw new NotFoundException("Talep", requestId);

            _context.Requests.Remove(request);
            await _context.SaveChangesAsync(CancellationToken.None);
        }
    }
}
