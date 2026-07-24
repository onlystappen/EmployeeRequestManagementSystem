using System.Security.Claims;
using ERMS.Domain.Enums;

namespace ERMS.Api.Common
{
    /// <summary>JWT claim'lerinden geçerli kullanıcı bilgisini okumak için yardımcı metotlar.</summary>
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal principal)
        {
            var value = principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue("sub");
            return int.Parse(value!);
        }

        public static Role GetRole(this ClaimsPrincipal principal)
        {
            var value = principal.FindFirstValue(ClaimTypes.Role)!;
            return Enum.Parse<Role>(value);
        }
    }
}
