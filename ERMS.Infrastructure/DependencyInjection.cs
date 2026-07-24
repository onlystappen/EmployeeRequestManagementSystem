using ERMS.Application.Common.Interfaces;
using ERMS.Application.Services;
using ERMS.Infrastructure.Authentication;
using Microsoft.Extensions.DependencyInjection;

namespace ERMS.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

            services.AddScoped<AuditLogService>();
            services.AddScoped<AuthService>();
            services.AddScoped<DepartmentService>();
            services.AddScoped<RequestService>();
            services.AddScoped<ApprovalService>();
            services.AddScoped<RequestTypeService>();
            services.AddScoped<RequestCommentService>();
            services.AddScoped<UserService>();

            return services;
        }
    }
}
