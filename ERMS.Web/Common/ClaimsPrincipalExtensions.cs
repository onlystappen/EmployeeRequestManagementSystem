using System.Security.Claims;

namespace ERMS.Web.Common
{
    /// <summary>Giriş çerezindeki (cookie) claim'lerden JWT ve kullanıcı bilgisini okumaya yarayan yardımcılar.</summary>
    public static class ClaimsPrincipalExtensions
    {
        public const string AccessTokenClaim = "access_token";

        public static string? GetAccessToken(this ClaimsPrincipal principal) =>
            principal.FindFirstValue(AccessTokenClaim);

        public static int GetUserId(this ClaimsPrincipal principal) =>
            int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        public static string GetRole(this ClaimsPrincipal principal) =>
            principal.FindFirstValue(ClaimTypes.Role) ?? "Employee";

        public static string GetFullName(this ClaimsPrincipal principal) =>
            principal.FindFirstValue(ClaimTypes.Name) ?? "";
    }
}
