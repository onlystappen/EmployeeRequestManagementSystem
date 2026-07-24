using ERMS.Application.DTOs.Approvals;
using ERMS.Application.DTOs.Auth;
using ERMS.Application.DTOs.Comments;
using ERMS.Application.DTOs.Common;
using ERMS.Application.DTOs.Departments;
using ERMS.Application.DTOs.Requests;
using ERMS.Application.DTOs.RequestTypes;
using ERMS.Application.DTOs.Users;

namespace ERMS.Web.Services
{
    /// <summary>ERMS.Api ile konuşan tipli HTTP istemcisi sözleşmesi.</summary>
    public interface IErmsApiClient
    {
        // Auth
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
        Task<bool> RegisterAsync(RegisterDto dto);

        // Requests
        Task<PagedResultDto<RequestListItemDto>> GetRequestsAsync(string? token, string? status, int? typeId, string? search, int page, int pageSize);
        Task<RequestDetailDto> GetRequestByIdAsync(string? token, int id);
        Task<RequestDetailDto> CreateRequestAsync(string? token, CreateRequestDto dto);
        Task<RequestDetailDto> UpdateRequestAsync(string? token, int id, UpdateRequestDto dto);
        Task CancelRequestAsync(string? token, int id);

        // Approvals
        Task<PagedResultDto<RequestListItemDto>> GetApprovalInboxAsync(string? token, int page, int pageSize);
        Task<ApprovalResultDto> ApproveAsync(string? token, int requestId, string? comment);
        Task<ApprovalResultDto> RejectAsync(string? token, int requestId, string? comment);

        // Comments
        Task<RequestCommentDto> AddCommentAsync(string? token, int requestId, string content);

        // RequestTypes
        Task<List<RequestTypeDto>> GetRequestTypesAsync(string? token, bool includeInactive);
        Task<RequestTypeDto> CreateRequestTypeAsync(string? token, SaveRequestTypeDto dto);
        Task UpdateRequestTypeAsync(string? token, int id, SaveRequestTypeDto dto);
        Task SetRequestTypeActiveAsync(string? token, int id, bool active);

        // Departments
        Task<List<DepartmentDto>> GetDepartmentsAsync(string? token);
        Task<DepartmentDto> CreateDepartmentAsync(string? token, SaveDepartmentDto dto);
        Task UpdateDepartmentAsync(string? token, int id, SaveDepartmentDto dto);
        Task DeleteDepartmentAsync(string? token, int id);

        // Users
        Task<List<UserDto>> GetUsersAsync(string? token, int? departmentId, string? role);
        Task<UserDto> GetUserByIdAsync(string? token, int id);
        Task UpdateUserAsync(string? token, int id, UpdateUserDto dto);
    }
}