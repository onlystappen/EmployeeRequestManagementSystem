namespace ERMS.Application.Common.Exceptions
{
    /// <summary>Giriş bilgileri hatalı olduğunda fırlatılır (HTTP 401 üretir).</summary>
    public class AuthenticationFailedException : Exception
    {
        public AuthenticationFailedException(string message = "E-posta veya parola hatalı.") : base(message) { }
    }
}
