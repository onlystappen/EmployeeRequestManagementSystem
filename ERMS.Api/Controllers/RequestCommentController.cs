using ERMS.Api.Common;
using ERMS.Application.DTOs.Comments;
using ERMS.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERMS.Api.Controllers
{
    /// <summary>Bölüm 2.6: Talep yorumları uç noktaları.</summary>
    [ApiController]
    [Route("api/requests/{requestId}/comments")]
    [Authorize]
    public class RequestCommentController : ControllerBase
    {
        private readonly RequestCommentService _commentService;

        public RequestCommentController(RequestCommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(int requestId, [FromBody] CreateCommentDto dto)
        {
            var result = await _commentService.AddCommentAsync(requestId, User.GetUserId(), User.GetRole(), dto);
            return Ok(result);
        }
    }
}
