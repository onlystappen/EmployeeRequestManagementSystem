using System.Net.Http.Json;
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
    public class ErmsApiClient : IErmsApiClient
    {
        private readonly HttpClient _httpClient;

        public ErmsApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // ==========================================
        // AUTHENTICATION
        // ==========================================
        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<LoginResponseDto>()
                   ?? throw new InvalidOperationException("Giriş yanıtı boş döndü.");
        }

        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", dto);
            return response.IsSuccessStatusCode;
        }

        // ==========================================
        // REQUESTS (TALEPLER)
        // ==========================================
        public async Task<PagedResultDto<RequestListItemDto>> GetRequestsAsync(string? token, string? status, int? typeId, string? search, int page, int pageSize)
        {
            SetAuthHeader(token);
            var query = $"api/requests?page={page}&pageSize={pageSize}";

            if (!string.IsNullOrEmpty(status)) query += $"&status={status}";
            if (typeId.HasValue) query += $"&typeId={typeId.Value}";
            if (!string.IsNullOrEmpty(search)) query += $"&search={search}";

            return await _httpClient.GetFromJsonAsync<PagedResultDto<RequestListItemDto>>(query)
                   ?? new PagedResultDto<RequestListItemDto>();
        }

        public async Task<RequestDetailDto> GetRequestByIdAsync(string? token, int id)
        {
            SetAuthHeader(token);
            return await _httpClient.GetFromJsonAsync<RequestDetailDto>($"api/requests/{id}")
                   ?? throw new InvalidOperationException("Talep detayı bulunamadı.");
        }

        public async Task<RequestDetailDto> CreateRequestAsync(string? token, CreateRequestDto dto)
        {
            SetAuthHeader(token);
            var response = await _httpClient.PostAsJsonAsync("api/requests", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<RequestDetailDto>()
                   ?? throw new InvalidOperationException("Talep oluşturma yanıtı alınamadı.");
        }

        public async Task<RequestDetailDto> UpdateRequestAsync(string? token, int id, UpdateRequestDto dto)
        {
            SetAuthHeader(token);
            var response = await _httpClient.PutAsJsonAsync($"api/requests/{id}", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<RequestDetailDto>()
                   ?? throw new InvalidOperationException("Talep güncelleme yanıtı alınamadı.");
        }

        public async Task CancelRequestAsync(string? token, int id)
        {
            SetAuthHeader(token);
            var response = await _httpClient.PostAsync($"api/requests/{id}/cancel", null);
            response.EnsureSuccessStatusCode();
        }

        // ==========================================
        // APPROVALS (ONAYLAR)
        // ==========================================
        public async Task<PagedResultDto<RequestListItemDto>> GetApprovalInboxAsync(string? token, int page, int pageSize)
        {
            SetAuthHeader(token);
            return await _httpClient.GetFromJsonAsync<PagedResultDto<RequestListItemDto>>($"api/approvals/inbox?page={page}&pageSize={pageSize}")
                   ?? new PagedResultDto<RequestListItemDto>();
        }

        public async Task<ApprovalResultDto> ApproveAsync(string? token, int requestId, string? comment)
        {
            SetAuthHeader(token);
            var response = await _httpClient.PostAsJsonAsync($"api/approvals/{requestId}/approve", new { Comment = comment });
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ApprovalResultDto>()
                   ?? throw new InvalidOperationException("Onay yanıtı alınamadı.");
        }

        public async Task<ApprovalResultDto> RejectAsync(string? token, int requestId, string? comment)
        {
            SetAuthHeader(token);
            var response = await _httpClient.PostAsJsonAsync($"api/approvals/{requestId}/reject", new { Comment = comment });
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ApprovalResultDto>()
                   ?? throw new InvalidOperationException("Red yanıtı alınamadı.");
        }

        // ==========================================
        // COMMENTS (YORUMLAR)
        // ==========================================
        public async Task<RequestCommentDto> AddCommentAsync(string? token, int requestId, string content)
        {
            SetAuthHeader(token);
            var response = await _httpClient.PostAsJsonAsync($"api/requests/{requestId}/comments", new { Content = content });
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<RequestCommentDto>()
                   ?? throw new InvalidOperationException("Yorum ekleme yanıtı alınamadı.");
        }

        // ==========================================
        // REQUEST TYPES (TALEP TÜRLERİ)
        // ==========================================
        public async Task<List<RequestTypeDto>> GetRequestTypesAsync(string? token, bool includeInactive)
        {
            SetAuthHeader(token);
            return await _httpClient.GetFromJsonAsync<List<RequestTypeDto>>($"api/requesttypes?includeInactive={includeInactive}")
                   ?? new List<RequestTypeDto>();
        }

        public async Task<RequestTypeDto> CreateRequestTypeAsync(string? token, SaveRequestTypeDto dto)
        {
            SetAuthHeader(token);
            var response = await _httpClient.PostAsJsonAsync("api/requesttypes", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<RequestTypeDto>()
                   ?? throw new InvalidOperationException("Talep türü oluşturulamadı.");
        }

        public async Task UpdateRequestTypeAsync(string? token, int id, SaveRequestTypeDto dto)
        {
            SetAuthHeader(token);
            var response = await _httpClient.PutAsJsonAsync($"api/requesttypes/{id}", dto);
            response.EnsureSuccessStatusCode();
        }

        public async Task SetRequestTypeActiveAsync(string? token, int id, bool active)
        {
            SetAuthHeader(token);
            var response = await _httpClient.PatchAsJsonAsync($"api/requesttypes/{id}/active", new { IsActive = active });
            response.EnsureSuccessStatusCode();
        }

        // ==========================================
        // DEPARTMENTS (DEPARTMANLAR)
        // ==========================================
        public async Task<List<DepartmentDto>> GetDepartmentsAsync(string? token)
        {
            SetAuthHeader(token);
            return await _httpClient.GetFromJsonAsync<List<DepartmentDto>>("api/departments")
                   ?? new List<DepartmentDto>();
        }

        public async Task<DepartmentDto> CreateDepartmentAsync(string? token, SaveDepartmentDto dto)
        {
            SetAuthHeader(token);
            var response = await _httpClient.PostAsJsonAsync("api/departments", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<DepartmentDto>()
                   ?? throw new InvalidOperationException("Departman oluşturulamadı.");
        }

        public async Task UpdateDepartmentAsync(string? token, int id, SaveDepartmentDto dto)
        {
            SetAuthHeader(token);
            var response = await _httpClient.PutAsJsonAsync($"api/departments/{id}", dto);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteDepartmentAsync(string? token, int id)
        {
            SetAuthHeader(token);
            var response = await _httpClient.DeleteAsync($"api/departments/{id}");
            response.EnsureSuccessStatusCode();
        }

        // ==========================================
        // USERS (KULLANICILAR)
        // ==========================================
        public async Task<List<UserDto>> GetUsersAsync(string? token, int? departmentId, string? role)
        {
            SetAuthHeader(token);
            var query = "api/users?";
            if (departmentId.HasValue) query += $"departmentId={departmentId.Value}&";
            if (!string.IsNullOrEmpty(role)) query += $"role={role}";

            return await _httpClient.GetFromJsonAsync<List<UserDto>>(query)
                   ?? new List<UserDto>();
        }

        public async Task<UserDto> GetUserByIdAsync(string? token, int id)
        {
            SetAuthHeader(token);
            return await _httpClient.GetFromJsonAsync<UserDto>($"api/users/{id}")
                   ?? throw new InvalidOperationException("Kullanıcı bulunamadı.");
        }

        public async Task UpdateUserAsync(string? token, int id, UpdateUserDto dto)
        {
            SetAuthHeader(token);
            var response = await _httpClient.PutAsJsonAsync($"api/users/{id}", dto);
            response.EnsureSuccessStatusCode();
        }

        // ==========================================
        // HELPER METHODS
        // ==========================================
        private void SetAuthHeader(string? token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }
    }
}