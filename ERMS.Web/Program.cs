using ERMS.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// ERMS.Api adresine istek atacak tipli HTTP istemcisi
// appsettings.json içindeki ApiSettings:BaseUrl okunuyor (varsayılan: http://localhost:5118/)
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5118/";

builder.Services.AddHttpClient<IErmsApiClient, ErmsApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

// Kullanıcı oturumu çerez (cookie) tabanlı tutulur; JWT token çerez içinde claim olarak saklanır
// ve her API isteğinde Authorization: Bearer başlığı olarak eklenir.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name = "ErmsWeb.Auth";
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Requests}/{action=Index}/{id?}");

app.Run();