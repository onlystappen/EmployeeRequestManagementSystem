using ERMS.Application.Common.Interfaces;
using ERMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERMS.Infrastructure.Persistence
{
    public class AppDbContext : DbContext, IApplicationDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<RequestType> RequestTypes { get; set; } = null!;
        public DbSet<Request> Requests { get; set; } = null!;
        public DbSet<RequestAttachment> RequestAttachments { get; set; } = null!;
        public DbSet<RequestComment> RequestComments { get; set; } = null!;
        public DbSet<RequestHistory> RequestHistories { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Approval> Approvals { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();

                entity.HasOne(u => u.Department)
                    .WithMany(d => d.Users)
                    .HasForeignKey(u => u.DepartmentId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(u => u.Manager)
                    .WithMany(u => u.DirectReports)
                    .HasForeignKey(u => u.ManagerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Request>(entity =>
            {
                entity.Property(r => r.Amount).HasColumnType("decimal(18,2)");

                entity.HasOne(r => r.Requester)
                    .WithMany(u => u.Requests)
                    .HasForeignKey(r => r.RequesterId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.RequestType)
                    .WithMany(rt => rt.Requests)
                    .HasForeignKey(r => r.RequestTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Approval>(entity =>
            {
                entity.HasOne(a => a.Request)
                    .WithMany(r => r.Approvals)
                    .HasForeignKey(a => a.RequestId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(a => a.Approver)
                    .WithMany()
                    .HasForeignKey(a => a.ApproverId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<RequestComment>(entity =>
            {
                entity.HasOne(c => c.Request)
                    .WithMany(r => r.Comments)
                    .HasForeignKey(c => c.RequestId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.Author)
                    .WithMany()
                    .HasForeignKey(c => c.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<RequestAttachment>(entity =>
            {
                entity.HasOne(a => a.Request)
                    .WithMany(r => r.Attachments)
                    .HasForeignKey(a => a.RequestId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RequestHistory>(entity =>
            {
                entity.HasOne(h => h.Request)
                    .WithMany(r => r.Histories)
                    .HasForeignKey(h => h.RequestId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(h => h.ChangedBy)
                    .WithMany()
                    .HasForeignKey(h => h.ChangedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(a => a.AuditLogId);
                entity.Property(a => a.Action).IsRequired().HasMaxLength(100);
                entity.Property(a => a.EntityName).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<RequestType>()
                .HasIndex(rt => rt.Name)
                .IsUnique();

            modelBuilder.Entity<Department>()
                .HasIndex(d => d.Name)
                .IsUnique();
        }
    }
}
