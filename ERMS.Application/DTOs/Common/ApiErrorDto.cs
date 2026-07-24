namespace ERMS.Application.DTOs.Common
{
    /// <summary>Tüm API hatalarının döndüğü standart hata modeli.</summary>
    public class ApiErrorDto
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public IDictionary<string, string[]>? Errors { get; set; }
    }
}
