using ERMS.Application.DTOs.Common;

namespace ERMS.Web.Services
{
    /// <summary>API'den dönen standart hata modelini (ApiErrorDto) taşıyan istisna.</summary>
    public class ApiException : Exception
    {
        public ApiErrorDto? Error { get; }
        public int StatusCode { get; }

        public ApiException(int statusCode, ApiErrorDto? error) : base(error?.Message ?? "API isteği başarısız oldu.")
        {
            StatusCode = statusCode;
            Error = error;
        }
    }
}
