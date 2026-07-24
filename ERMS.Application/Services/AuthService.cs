using ERMS.Application.Common.Exceptions;
using ERMS.Application.Common.Interfaces;
using ERMS.Application.Common.Security;
using ERMS.Application.DTOs.Auth;
using ERMS.Domain.Entities;
using ERMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ERMS.Application.Services
{
    /// <summary>Kimlik doğrulama ve kullanıcı kaydı işlemlerini yönetir.</summary>
    public class AuthService
    {
        private readonly IApplicationDbContext _context;
        private readonly IJwtTokenGenerator _tokenGenerator;
        private readonly AuditLogService _auditLogService;

        public AuthService(IApplicationDbContext context, IJwtTokenGenerator tokenGenerator, AuditLogService auditLogService)
        {
            _context = context;
            _tokenGenerator = tokenGenerator;
            _auditLogService = auditLogService;
        }

        /// <summary>US-01: Kullanıcı e-posta ve parolasıyla giriş yapar, başarılıysa JWT döner.</summary>
        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

            if (user == null || !PasswordHasher.Verify(loginDto.Password, user.PasswordHash))
                throw new AuthenticationFailedException();

            if (!user.IsActive)
                throw new AuthenticationFailedException("Kullanıcı pasif durumda, giriş yapılamaz.");

            var (token, expiresAt) = _tokenGenerator.GenerateToken(user);

            await _auditLogService.LogAsync(user.UserId, "UserLoggedIn", "User", user.UserId, "Kullanıcı giriş yaptı.");

            return new LoginResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = new UserSummaryDto
                {
                    Id = user.UserId,
                    FullName = user.FullName,
                    Role = user.Role.ToString()
                }
            };
        }

        public async Task RegisterAsync(RegisterDto registerDto)
        {
            var existingUser = await _context.Users.AnyAsync(u => u.Email == registerDto.Email);
            if (existingUser)
                throw new ValidationAppException("email", "Bu e-posta adresi zaten kullanılıyor.");

            var user = new User
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Email = registerDto.Email,
                PasswordHash = PasswordHasher.Hash(registerDto.Password),
                Role = Enum.IsDefined(typeof(Role), registerDto.Role) ? (Role)registerDto.Role : Role.Employee,
                DepartmentId = registerDto.DepartmentId,
                ManagerId = registerDto.ManagerId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(CancellationToken.None);

            await _auditLogService.LogAsync(user.UserId, "UserRegistered", "User", user.UserId, $"Yeni kullanıcı kaydı: {user.Email}");
        }
    }
}
