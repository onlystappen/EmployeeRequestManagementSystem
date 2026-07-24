using ERMS.Application.Common.Exceptions;
using ERMS.Application.Common.Interfaces;
using ERMS.Application.DTOs.Comments;
using ERMS.Domain.Entities;
using ERMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ERMS.Application.Services
{
    /// <summary>Bölüm 2.6: Talep yorumlarını yönetir.</summary>
    public class RequestCommentService
    {
        private readonly IApplicationDbContext _context;
        private readonly AuditLogService _auditLogService;

        public RequestCommentService(IApplicationDbContext context, AuditLogService auditLogService)
        {
            _context = context;
            _auditLogService = auditLogService;
        }

        public async Task<RequestCommentDto> AddCommentAsync(int requestId, int authorId, Role authorRole, CreateCommentDto dto)
        {
            var request = await _context.Requests.Include(r => r.Requester)
                .FirstOrDefaultAsync(r => r.RequestId == requestId);

            if (request == null)
                throw new NotFoundException("Talep", requestId);

            var canComment = authorRole == Role.Admin
                              || request.RequesterId == authorId
                              || (authorRole == Role.Manager && request.Requester.ManagerId == authorId);

            if (!canComment)
                throw new ForbiddenAccessException("Bu talebe yorum ekleme yetkiniz yok.");

            var comment = new RequestComment
            {
                RequestId = requestId,
                AuthorId = authorId,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow
            };

            _context.RequestComments.Add(comment);
            await _context.SaveChangesAsync(CancellationToken.None);

            await _auditLogService.LogAsync(authorId, "CommentAdded", "Request", requestId, "Talebe yorum eklendi.");

            var author = await _context.Users.FirstAsync(u => u.UserId == authorId);

            return new RequestCommentDto
            {
                Id = comment.RequestCommentId,
                RequestId = requestId,
                AuthorName = author.FullName,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt
            };
        }
    }
}
