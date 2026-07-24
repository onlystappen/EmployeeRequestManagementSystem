using ERMS.Application.DTOs.Departments;
using ERMS.Application.DTOs.RequestTypes;
using ERMS.Application.DTOs.Users;
using ERMS.Web.Common;
using ERMS.Web.Models;
using ERMS.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERMS.Web.Controllers
{
    /// <summary>Ekran 6 — Admin paneli: talep türü, departman ve kullanıcı yönetimi (US-08).</summary>
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IErmsApiClient _api;

        public AdminController(IErmsApiClient api)
        {
            _api = api;
        }

        private string? Token => User.GetAccessToken();

        // ----- Talep Türleri -----

        [HttpGet]
        public async Task<IActionResult> RequestTypes()
        {
            var types = await _api.GetRequestTypesAsync(Token, includeInactive: true);
            return View(new RequestTypeAdminViewModel { RequestTypes = types });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRequestType(SaveRequestTypeDto newRequestType)
        {
            try
            {
                await _api.CreateRequestTypeAsync(Token, newRequestType);
                TempData["SuccessMessage"] = "Talep türü oluşturuldu.";
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Error?.Message ?? "Talep türü oluşturulamadı.";
            }
            return RedirectToAction(nameof(RequestTypes));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateRequestType(int id, string name, string description, bool requiresApproval, bool isActive)
        {
            try
            {
                await _api.UpdateRequestTypeAsync(Token, id, new SaveRequestTypeDto
                {
                    Name = name,
                    Description = description,
                    RequiresApproval = requiresApproval,
                    IsActive = isActive
                });
                TempData["SuccessMessage"] = "Talep türü güncellendi.";
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Error?.Message ?? "Talep türü güncellenemedi.";
            }
            return RedirectToAction(nameof(RequestTypes));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleRequestTypeActive(int id, bool active)
        {
            try
            {
                await _api.SetRequestTypeActiveAsync(Token, id, active);
                TempData["SuccessMessage"] = active ? "Talep türü aktifleştirildi." : "Talep türü pasifleştirildi.";
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Error?.Message ?? "İşlem başarısız oldu.";
            }
            return RedirectToAction(nameof(RequestTypes));
        }

        // ----- Departmanlar -----

        [HttpGet]
        public async Task<IActionResult> Departments()
        {
            var departments = await _api.GetDepartmentsAsync(Token);
            return View(new DepartmentAdminViewModel { Departments = departments });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDepartment(SaveDepartmentDto newDepartment)
        {
            try
            {
                await _api.CreateDepartmentAsync(Token, newDepartment);
                TempData["SuccessMessage"] = "Departman oluşturuldu.";
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Error?.Message ?? "Departman oluşturulamadı.";
            }
            return RedirectToAction(nameof(Departments));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateDepartment(int id, string name, string? description)
        {
            try
            {
                await _api.UpdateDepartmentAsync(Token, id, new SaveDepartmentDto { Name = name, Description = description });
                TempData["SuccessMessage"] = "Departman güncellendi.";
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Error?.Message ?? "Departman güncellenemedi.";
            }
            return RedirectToAction(nameof(Departments));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            try
            {
                await _api.DeleteDepartmentAsync(Token, id);
                TempData["SuccessMessage"] = "Departman silindi.";
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Error?.Message ?? "Departman silinemedi.";
            }
            return RedirectToAction(nameof(Departments));
        }

        // ----- Kullanıcılar -----

        [HttpGet]
        public async Task<IActionResult> Users()
        {
            var users = await _api.GetUsersAsync(Token, null, null);
            return View(new UserAdminViewModel { Users = users });
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            var user = await _api.GetUserByIdAsync(Token, id);
            var departments = await _api.GetDepartmentsAsync(Token);
            var users = await _api.GetUsersAsync(Token, null, null);

            ViewBag.Departments = departments;
            ViewBag.PossibleManagers = users.Where(u => u.UserId != id).ToList();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(int id, UpdateUserDto dto)
        {
            try
            {
                await _api.UpdateUserAsync(Token, id, dto);
                TempData["SuccessMessage"] = "Kullanıcı güncellendi.";
                return RedirectToAction(nameof(Users));
            }
            catch (ApiException ex)
            {
                TempData["ErrorMessage"] = ex.Error?.Message ?? "Kullanıcı güncellenemedi.";
                return RedirectToAction(nameof(EditUser), new { id });
            }
        }
    }
}
