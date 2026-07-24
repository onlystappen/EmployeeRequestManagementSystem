using ERMS.Application.Common.Security;
using ERMS.Domain.Entities;
using ERMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ERMS.Infrastructure.Persistence
{
    /// <summary>Uygulama ilk kez ayağa kalktığında temel referans verilerini (departman, talep türü, kullanıcı) tohumlar.</summary>
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (!await context.Departments.AnyAsync())
            {
                context.Departments.AddRange(
                    new Department { Name = "Bilgi Teknolojileri", Description = "Yazılım ve altyapı ekibi" },
                    new Department { Name = "İnsan Kaynakları", Description = "İK süreçleri" },
                    new Department { Name = "Satış", Description = "Satış ve müşteri ilişkileri" }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.RequestTypes.AnyAsync())
            {
                context.RequestTypes.AddRange(
                    new RequestType { Name = "İzin", Description = "Yıllık izin talepleri", RequiresApproval = true, IsActive = true },
                    new RequestType { Name = "Masraf", Description = "Masraf/harcama talepleri", RequiresApproval = true, IsActive = true },
                    new RequestType { Name = "Donanım", Description = "Donanım/ekipman talepleri", RequiresApproval = true, IsActive = true },
                    new RequestType { Name = "Genel", Description = "Diğer genel talepler", RequiresApproval = false, IsActive = true }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.Users.AnyAsync())
            {
                var itDept = await context.Departments.FirstAsync(d => d.Name == "Bilgi Teknolojileri");

                var admin = new User
                {
                    FirstName = "Ayşe",
                    LastName = "Admin",
                    Email = "admin@erms.com",
                    PasswordHash = PasswordHasher.Hash("Admin123!"),
                    Role = Role.Admin,
                    DepartmentId = itDept.DepartmentId,
                    IsActive = true
                };
                context.Users.Add(admin);
                await context.SaveChangesAsync();

                var manager = new User
                {
                    FirstName = "Mehmet",
                    LastName = "Demir",
                    Email = "manager@erms.com",
                    PasswordHash = PasswordHasher.Hash("Manager123!"),
                    Role = Role.Manager,
                    DepartmentId = itDept.DepartmentId,
                    IsActive = true
                };
                context.Users.Add(manager);
                await context.SaveChangesAsync();

                var employee = new User
                {
                    FirstName = "Ahmet",
                    LastName = "Yılmaz",
                    Email = "employee@erms.com",
                    PasswordHash = PasswordHasher.Hash("Employee123!"),
                    Role = Role.Employee,
                    DepartmentId = itDept.DepartmentId,
                    ManagerId = manager.UserId,
                    IsActive = true
                };
                context.Users.Add(employee);
                await context.SaveChangesAsync();
            }
        }
    }
}
