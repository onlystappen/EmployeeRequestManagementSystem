using ERMS.Application.DTOs.Auth;
using ERMS.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERMS.Api.Controllers
{
    /// <summary>Kimlik doğrulama uç noktaları (Bölüm 5.2).</summary>
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        /// <summary>US-01: E-posta ve parola ile giriş yapar, JWT token döner.</summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var result = await _authService.LoginAsync(loginDto);
            return Ok(result);
        }

        /// <summary>Yeni kullanıcı kaydı oluşturur.</summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            await _authService.RegisterAsync(registerDto);
            return Ok(new { message = "Kullanıcı kaydı başarıyla oluşturuldu." });
        }
    }
}
