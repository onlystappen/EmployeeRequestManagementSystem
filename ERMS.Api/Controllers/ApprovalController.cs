using ERMS.Api.Common;
using ERMS.Application.DTOs.Approvals;
using ERMS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERMS.Api.Controllers
{
    /// <summary>Onay akışı uç noktaları (Bölüm 5.5 / US-06).</summary>
    [Route("api/approvals")]
    [ApiController]
    [Authorize]
    public class ApprovalController : ControllerBase
    {
        private readonly ApprovalService _approvalService;

        public ApprovalController(ApprovalService approvalService)
        {
            _approvalService = approvalService;
        }

        /// <summary>Yöneticiye bağlı, bekleyen (Pending) talepleri döner (Onay Kutusu ekranı).</summary>
        [HttpGet("inbox")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> GetInbox([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _approvalService.GetPendingApprovalsForManagerAsync(User.GetUserId(), page, pageSize);
            return Ok(result);
        }

        /// <summary>Bir talebe ait tüm onay/red kayıtlarını döner.</summary>
        [HttpGet("request/{requestId}")]
        public async Task<IActionResult> GetByRequestId(int requestId)
        {
            var approvals = await _approvalService.GetApprovalsByRequestIdAsync(requestId);
            return Ok(approvals);
        }

        /// <summary>Talebi onaylar. Yalnızca ilgili talebin yöneticisi veya Admin kullanabilir.</summary>
        [HttpPost("{requestId}/approve")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> Approve(int requestId, [FromBody] ApprovalDecisionDto dto)
        {
            var result = await _approvalService.ApproveAsync(requestId, User.GetUserId(), User.GetRole(), dto.Comment);
            return Ok(result);
        }

        /// <summary>Talebi reddeder. Gerekçe (comment) zorunludur.</summary>
        [HttpPost("{requestId}/reject")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> Reject(int requestId, [FromBody] ApprovalDecisionDto dto)
        {
            var result = await _approvalService.RejectAsync(requestId, User.GetUserId(), User.GetRole(), dto.Comment);
            return Ok(result);
        }
    }
}
