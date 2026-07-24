namespace ERMS.Application.Common.Exceptions
{
    /// <summary>Kullanıcının işlemi yapmaya yetkisi olmadığında fırlatılır (HTTP 403 üretir).</summary>
    public class ForbiddenAccessException : Exception
    {
        public ForbiddenAccessException(string message = "Bu işlemi yapmaya yetkiniz yok.") : base(message) { }
    }
}
