using ERMS.Web.Common;
using ERMS.Web.Models;
using ERMS.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERMS.Web.Controllers
{
    /// <summary>Ekran 5 — Yönetici Onay Kutusu (US-06).</summary>
    [Authorize(Roles = "Manager,Admin")]
    public class ApprovalsController : Controller
    {
        private readonly IErmsApiClient _api;

        public ApprovalsController(IErmsApiClient api)
        {
            _api = api;
        }

        private string? Token => User.GetAccessToken();

        [HttpGet]
        public async Task<IActionResult> Inbox(int page = 1)
        {
            var result = await _api.GetApprovalInboxAsync(Token, page, 10);

            var vm = new RequestListViewModel
            {
                Result = result,
                Title = "Onay Kutusu",
                IsApprovalInbox = true
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int requestId, string? comment, string? returnUrl)
        {
            try
            {
                await _api.ApproveAsync(Token, requestId, comment);
                TempData["SuccessMessage"] = "Talep onaylandı.";
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Error?.Message ?? "Talep onaylanamadı.";
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction(nameof(Inbox));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int requestId, string comment, string? returnUrl)
        {
            try
            {
                await _api.RejectAsync(Token, requestId, comment);
                TempData["SuccessMessage"] = "Talep reddedildi.";
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Error?.Message ?? "Talep reddedilemedi. Reddetme gerekçesi zorunludur.";
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction(nameof(Inbox));
        }
    }
}
