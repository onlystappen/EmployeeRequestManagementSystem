namespace ERMS.Application.Common.Exceptions
{
    /// <summary>İstenen kaynak bulunamadığında fırlatılır (HTTP 404 üretir).</summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string entityName, object key)
            : base($"{entityName} bulunamadı. (Id: {key})") { }

        public NotFoundException(string message) : base(message) { }
    }
}
