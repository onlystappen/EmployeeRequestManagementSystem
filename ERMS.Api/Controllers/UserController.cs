using ERMS.Api.Common;
using ERMS.Application.DTOs.Users;
using ERMS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERMS.Api.Controllers
{
    /// <summary>Bölüm 2.2: Kullanıcı yönetimi uç noktaları.</summary>
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        /// <summary>Giriş yapmış kullanıcının kendi profilini döner.</summary>
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var result = await _userService.GetByIdAsync(User.GetUserId());
            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> GetAll([FromQuery] int? departmentId, [FromQuery] string? role)
        {
            var result = await _userService.GetAllAsync(departmentId, role);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _userService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
        {
            await _userService.UpdateAsync(id, dto);
            return Ok(new { message = "Kullanıcı güncellendi." });
        }
    }
}
