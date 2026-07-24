using System.Security.Claims;
using ERMS.Application.DTOs.Auth;
using ERMS.Web.Common;
using ERMS.Web.Models;
using ERMS.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERMS.Web.Controllers
{
    /// <summary>Ekran 1 — Giriş ve Kayıt ekranları.</summary>
    public class AccountController : Controller
    {
        private readonly IErmsApiClient _api;

        public AccountController(IErmsApiClient api)
        {
            _api = api;
        }

        #region Login

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Requests");

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _api.LoginAsync(new LoginDto { Email = model.Email, Password = model.Password });

                var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, result.User.Id.ToString()),
                    new(ClaimTypes.Name, result.User.FullName),
                    new(ClaimTypes.Role, result.User.Role),
                    new(ClaimsPrincipalExtensions.AccessTokenClaim, result.Token)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity),
                    new AuthenticationProperties { ExpiresUtc = result.ExpiresAt, IsPersistent = true });

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Requests");
            }
            catch (ApiException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Error?.Message ?? "E-posta veya parola hatalı.");
                return View(model);
            }
        }

        #endregion

        #region Register

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Requests");

            return View(new RegisterDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                var success = await _api.RegisterAsync(dto);
                if (success)
                {
                    TempData["SuccessMessage"] = "Kayıt başarıyla oluşturuldu! Şimdi giriş yapabilirsiniz.";
                    return RedirectToAction("Login");
                }

                ModelState.AddModelError(string.Empty, "Kayıt işlemi gerçekleştirilemedi.");
                return View(dto);
            }
            catch (ApiException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Error?.Message ?? "Kayıt işlemi sırasında bir hata oluştu.");
                return View(dto);
            }
        }

        #endregion

        #region Logout & AccessDenied

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [Authorize]
        public IActionResult AccessDenied() => View();

        #endregion
    }
}