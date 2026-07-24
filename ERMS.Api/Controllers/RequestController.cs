using ERMS.Api.Common;
using ERMS.Application.DTOs.Requests;
using ERMS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERMS.Api.Controllers
{
    /// <summary>Talep yaşam döngüsü uç noktaları (Bölüm 5.3 / 5.4).</summary>
    [Route("api/requests")]
    [ApiController]
    [Authorize]
    public class RequestController : ControllerBase
    {
        private readonly RequestService _requestService;

        public RequestController(RequestService requestService)
        {
            _requestService = requestService;
        }

        /// <summary>US-04: Talepleri filtreleme, arama ve sayfalama ile listeler.</summary>
        [HttpGet]
        public async Task<IActionResult> GetRequests(
            [FromQuery] string? status, [FromQuery] int? typeId, [FromQuery] string? search,
            [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _requestService.GetRequestsAsync(User.GetUserId(), User.GetRole(), status, typeId, search, page, pageSize);
            return Ok(result);
        }

        /// <summary>US-07: Talep detayını; onay, geçmiş ve yorum bilgileriyle döner.</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _requestService.GetRequestByIdAsync(id, User.GetUserId(), User.GetRole());
            return Ok(result);
        }

        /// <summary>US-02 / US-03: Yeni talep oluşturur (taslak ya da gönderilmiş olarak).</summary>
        [HttpPost]
        public async Task<IActionResult> CreateRequest([FromBody] CreateRequestDto dto)
        {
            var result = await _requestService.CreateRequestAsync(User.GetUserId(), dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        /// <summary>US-03: Sahibi tarafından taslak talebi günceller ya da gönderir.</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRequest(int id, [FromBody] UpdateRequestDto dto)
        {
            var result = await _requestService.UpdateRequestAsync(id, User.GetUserId(), dto);
            return Ok(result);
        }

        /// <summary>US-05: Bekleyen ya da taslak durumundaki talebi iptal eder.</summary>
        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> CancelRequest(int id)
        {
            await _requestService.CancelRequestAsync(id, User.GetUserId());
            return Ok(new { message = "Talep başarıyla iptal edildi." });
        }

        /// <summary>Yalnızca Admin: Bir talebi kalıcı olarak siler.</summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            await _requestService.DeleteRequestAsync(id);
            return Ok(new { message = "Talep başarıyla silindi." });
        }
    }
}
