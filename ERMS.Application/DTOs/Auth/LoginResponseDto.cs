namespace ERMS.Application.DTOs.Auth
{
    /// <summary>Bölüm 5.2'deki API sözleşmesine uygun giriş yanıtı.</summary>
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public UserSummaryDto User { get; set; } = null!;
    }
}
