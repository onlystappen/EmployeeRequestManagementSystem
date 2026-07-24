using ERMS.Domain.Entities;

namespace ERMS.Application.Common.Interfaces
{
    public interface IJwtTokenGenerator
    {
        /// <summary>Kullanıcı için imzalı bir JWT token üretir ve son geçerlilik zamanını döner.</summary>
        (string Token, DateTime ExpiresAt) GenerateToken(User user);
    }
}
