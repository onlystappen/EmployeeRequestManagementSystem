using ERMS.Application.DTOs.Users;

namespace ERMS.Web.Models
{
    public class UserAdminViewModel
    {
        public List<UserDto> Users { get; set; } = new();
    }
}
