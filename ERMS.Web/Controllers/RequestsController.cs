using ERMS.Application.DTOs.Requests;
using ERMS.Web.Common;
using ERMS.Web.Models;
using ERMS.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERMS.Web.Controllers
{
    /// <summary>Ekran 2 (Taleplerim), Ekran 3 (Yeni Talep) ve Ekran 4 (Talep Detayı).</summary>
    [Authorize]
    public class RequestsController : Controller
    {
        private readonly IErmsApiClient _api;

        public RequestsController(IErmsApiClient api)
        {
            _api = api;
        }

        private string? Token => User.GetAccessToken();

        /// <summary>US-04: Talepleri filtreleme, arama ve sayfalama ile listeler.</summary>
        [HttpGet]
        public async Task<IActionResult> Index(string? status, int? typeId, string? search, int page = 1)
        {
            var result = await _api.GetRequestsAsync(Token, status, typeId, search, page, 10);
            var types = await _api.GetRequestTypesAsync(Token, includeInactive: false);

            var vm = new RequestListViewModel
            {
                Result = result,
                RequestTypes = types,
                Status = status,
                TypeId = typeId,
                Search = search,
                Title = "Taleplerim",
                IsApprovalInbox = false
            };
            return View(vm);
        }

        /// <summary>US-07: Talep detayı; onay, geçmiş ve yorum bilgileriyle birlikte gösterilir.</summary>
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var detail = await _api.GetRequestByIdAsync(Token, id);
                return View(detail);
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Error?.Message ?? "Talep bulunamadı.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>US-02: Yeni talep oluşturma formu.</summary>
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var types = await _api.GetRequestTypesAsync(Token, includeInactive: false);
            return View(new RequestFormViewModel { RequestTypes = types, Priority = "Normal" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RequestFormViewModel model, string submitAction)
        {
            if (!ModelState.IsValid)
            {
                model.RequestTypes = await _api.GetRequestTypesAsync(Token, includeInactive: false);
                return View(model);
            }

            var dto = new CreateRequestDto
            {
                RequestTypeId = model.RequestTypeId,
                Title = model.Title,
                Description = model.Description,
                Priority = model.Priority,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Amount = model.Amount,
                SaveAsDraft = submitAction == "draft"
            };

            try
            {
                var created = await _api.CreateRequestAsync(Token, dto);
                TempData["SuccessMessage"] = dto.SaveAsDraft ? "Talep taslak olarak kaydedildi." : "Talep başarıyla gönderildi.";
                return RedirectToAction(nameof(Details), new { id = created.Id });
            }
            catch (ApiException ex)
            {
                AddApiErrorsToModelState(ex);
                model.RequestTypes = await _api.GetRequestTypesAsync(Token, includeInactive: false);
                return View(model);
            }
        }

        /// <summary>US-03: Sahibi olduğu taslak talebi düzenleme formu.</summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var detail = await _api.GetRequestByIdAsync(Token, id);
                var types = await _api.GetRequestTypesAsync(Token, includeInactive: false);

                var model = new RequestFormViewModel
                {
                    RequestId = detail.Id,
                    RequestTypeId = detail.RequestTypeId,
                    Title = detail.Title,
                    Description = detail.Description,
                    Priority = detail.Priority,
                    StartDate = detail.StartDate,
                    EndDate = detail.EndDate,
                    Amount = detail.Amount,
                    RequestTypes = types
                };
                return View(model);
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Error?.Message ?? "Talep bulunamadı.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RequestFormViewModel model, string submitAction)
        {
            if (!ModelState.IsValid)
            {
                model.RequestTypes = await _api.GetRequestTypesAsync(Token, includeInactive: false);
                return View(model);
            }

            var dto = new UpdateRequestDto
            {
                RequestTypeId = model.RequestTypeId,
                Title = model.Title,
                Description = model.Description,
                Priority = model.Priority,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Amount = model.Amount,
                SaveAsDraft = submitAction == "draft"
            };

            try
            {
                await _api.UpdateRequestAsync(Token, id, dto);
                TempData["SuccessMessage"] = dto.SaveAsDraft ? "Taslak güncellendi." : "Talep gönderildi.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (ApiException ex)
            {
                AddApiErrorsToModelState(ex);
                model.RequestTypes = await _api.GetRequestTypesAsync(Token, includeInactive: false);
                return View(model);
            }
        }

        /// <summary>US-05: Bekleyen ya da taslak durumundaki talebi iptal eder.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                await _api.CancelRequestAsync(Token, id);
                TempData["SuccessMessage"] = "Talep iptal edildi.";
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Error?.Message ?? "Talep iptal edilemedi.";
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        /// <summary>Talep detay ekranından yeni yorum ekler.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int id, string content)
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                try
                {
                    await _api.AddCommentAsync(Token, id, content);
                }
                catch (ApiException ex)
                {
                    TempData["ErrorMessage"] = ex.Error?.Message ?? "Yorum eklenemedi.";
                }
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        private void AddApiErrorsToModelState(ApiException ex)
        {
            if (ex.Error?.Errors != null)
            {
                foreach (var (field, messages) in ex.Error.Errors)
                    foreach (var message in messages)
                        ModelState.AddModelError(field, message);
            }
            else
            {
                ModelState.AddModelError(string.Empty, ex.Error?.Message ?? "İşlem sırasında bir hata oluştu.");
            }
        }
    }
}
