using ERMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERMS.Application.Common.Interfaces
{
    /// <summary>
    /// Application katmanının veritabanına erişim için ihtiyaç duyduğu sözleşme.
    /// Infrastructure katmanındaki AppDbContext bu arayüzü uygular (Dependency Inversion).
    /// </summary>
    public interface IApplicationDbContext
    {
        DbSet<User> Users { get; set; }
        DbSet<Department> Departments { get; set; }
        DbSet<RequestType> RequestTypes { get; set; }
        DbSet<Request> Requests { get; set; }
        DbSet<Approval> Approvals { get; set; }
        DbSet<RequestComment> RequestComments { get; set; }
        DbSet<RequestAttachment> RequestAttachments { get; set; }
        DbSet<RequestHistory> RequestHistories { get; set; }
        DbSet<AuditLog> AuditLogs { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
