using ERMS.Application.DTOs.RequestTypes;
using ERMS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERMS.Api.Controllers
{
    /// <summary>US-08: Admin tarafından talep türü yönetimi.</summary>
    [ApiController]
    [Route("api/requesttypes")] // Web projesiyle birebir uyumlu hale getirildi
    [Authorize]
    public class RequestTypeController : ControllerBase
    {
        private readonly RequestTypeService _requestTypeService;

        public RequestTypeController(RequestTypeService requestTypeService)
        {
            _requestTypeService = requestTypeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool includeInactive = false)
        {
            var result = await _requestTypeService.GetAllAsync(includeInactive);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] SaveRequestTypeDto dto)
        {
            var result = await _requestTypeService.CreateAsync(dto);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] SaveRequestTypeDto dto)
        {
            await _requestTypeService.UpdateAsync(id, dto);
            return Ok(new { message = "Talep türü güncellendi." });
        }

        [HttpPatch("{id}/active")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetActive(int id, [FromBody] SetActiveRequestDto dto)
        {
            await _requestTypeService.SetActiveAsync(id, dto.IsActive);
            return Ok(new { message = dto.IsActive ? "Talep türü aktifleştirildi." : "Talep türü pasifleştirildi." });
        }

        [HttpPost("{id}/activate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Activate(int id)
        {
            await _requestTypeService.SetActiveAsync(id, true);
            return Ok(new { message = "Talep türü aktifleştirildi." });
        }

        [HttpPost("{id}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Deactivate(int id)
        {
            await _requestTypeService.SetActiveAsync(id, false);
            return Ok(new { message = "Talep türü pasifleştirildi." });
        }
    }

    public class SetActiveRequestDto
    {
        public bool IsActive { get; set; }
    }
}