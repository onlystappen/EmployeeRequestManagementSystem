namespace ERMS.Application.Common.Exceptions
{
    /// <summary>İş kuralı / alan doğrulama hatalarında fırlatılır (HTTP 400 üretir).</summary>
    public class ValidationAppException : Exception
    {
        public IDictionary<string, string[]> Errors { get; }

        public ValidationAppException(string message) : base(message)
        {
            Errors = new Dictionary<string, string[]>();
        }

        public ValidationAppException(string field, string error)
            : base("Doğrulama hatası.")
        {
            Errors = new Dictionary<string, string[]> { { field, new[] { error } } };
        }

        public ValidationAppException(IDictionary<string, string[]> errors)
            : base("Doğrulama hatası.")
        {
            Errors = errors;
        }
    }
}
