using ERMS.Application.Common.Exceptions;
using ERMS.Application.Common.Interfaces;
using ERMS.Application.DTOs.Approvals;
using ERMS.Application.DTOs.Common;
using ERMS.Application.DTOs.Requests;
using ERMS.Domain.Entities;
using ERMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ERMS.Application.Services
{
    /// <summary>Onay akışı (Bölüm 2.5 / US-06) iş kurallarını yönetir.</summary>
    public class ApprovalService
    {
        private readonly IApplicationDbContext _context;
        private readonly AuditLogService _auditLogService;

        public ApprovalService(IApplicationDbContext context, AuditLogService auditLogService)
        {
            _context = context;
            _auditLogService = auditLogService;
        }

        private async Task<Request> LoadRequestForDecisionAsync(int requestId, int approverId, Role approverRole)
        {
            var request = await _context.Requests
                .Include(r => r.Requester)
                .FirstOrDefaultAsync(r => r.RequestId == requestId);

            if (request == null)
                throw new NotFoundException("Talep", requestId);

            if (request.Status != RequestStatus.Pending)
                throw new BusinessRuleException("Yalnızca beklemede olan talepler onaylanabilir/reddedilebilir.");

            var isOwnersManager = request.Requester.ManagerId == approverId;
            if (approverRole != Role.Admin && !isOwnersManager)
                throw new ForbiddenAccessException("Bu talebi karara bağlama yetkiniz yok.");

            return request;
        }

        /// <summary>Talebi onaylar; Approval kaydı ve durum geçmişi oluşturur.</summary>
        public async Task<ApprovalResultDto> ApproveAsync(int requestId, int approverId, Role approverRole, string? comment)
        {
            var request = await LoadRequestForDecisionAsync(requestId, approverId, approverRole);
            return await ApplyDecisionAsync(request, approverId, "Approved", RequestStatus.Approved, comment);
        }

        /// <summary>Talebi reddeder; red gerekçesi (comment) zorunludur.</summary>
        public async Task<ApprovalResultDto> RejectAsync(int requestId, int approverId, Role approverRole, string? comment)
        {
            if (string.IsNullOrWhiteSpace(comment))
                throw new ValidationAppException("comment", "Reddetme gerekçesi zorunludur.");

            var request = await LoadRequestForDecisionAsync(requestId, approverId, approverRole);
            return await ApplyDecisionAsync(request, approverId, "Rejected", RequestStatus.Rejected, comment);
        }

        private async Task<ApprovalResultDto> ApplyDecisionAsync(
            Request request, int approverId, string decision, RequestStatus newStatus, string? comment)
        {
            var oldStatus = request.Status;

            var approval = new Approval
            {
                RequestId = request.RequestId,
                ApproverId = approverId,
                Decision = decision,
                Comment = comment,
                DecidedAt = DateTime.UtcNow
            };
            _context.Approvals.Add(approval);

            request.Status = newStatus;
            request.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(CancellationToken.None);

            _context.RequestHistories.Add(new RequestHistory
            {
                RequestId = request.RequestId,
                ChangedById = approverId,
                OldStatus = oldStatus.ToString(),
                NewStatus = newStatus.ToString(),
                Note = comment,
                ChangedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync(CancellationToken.None);

            var approver = await _context.Users.FirstAsync(u => u.UserId == approverId);

            await _auditLogService.LogAsync(approverId, "ApprovalDecisionMade", "Request", request.RequestId,
                $"Talep {decision}. Yorum: {comment ?? "Yok"}");

            return new ApprovalResultDto
            {
                RequestId = request.RequestId,
                Status = newStatus.ToString(),
                DecidedBy = approver.FullName,
                DecidedAt = approval.DecidedAt
            };
        }

        public async Task<List<ApprovalDto>> GetApprovalsByRequestIdAsync(int requestId)
        {
            return await _context.Approvals
                .Where(a => a.RequestId == requestId)
                .Include(a => a.Approver)
                .OrderBy(a => a.DecidedAt)
                .Select(a => new ApprovalDto
                {
                    ApprovalId = a.ApprovalId,
                    RequestId = a.RequestId,
                    ApproverId = a.ApproverId,
                    ApproverName = a.Approver.FirstName + " " + a.Approver.LastName,
                    Decision = a.Decision,
                    Comment = a.Comment,
                    DecidedAt = a.DecidedAt
                })
                .ToListAsync();
        }

        /// <summary>Ekran 5 — Yönetici Onay Kutusu: yöneticiye bağlı bekleyen talepleri sayfalı olarak döner.</summary>
        public async Task<PagedResultDto<RequestListItemDto>> GetPendingApprovalsForManagerAsync(int managerId, int page, int pageSize)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize is < 1 or > 100 ? 10 : pageSize;

            var query = _context.Requests
                .Include(r => r.RequestType)
                .Include(r => r.Requester)
                .Where(r => r.Status == RequestStatus.Pending && r.Requester.ManagerId == managerId);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(r => r.CreatedAt)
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

            return new PagedResultDto<RequestListItemDto> { Page = page, PageSize = pageSize, TotalCount = totalCount, Items = items };
        }
    }
}
