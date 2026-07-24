namespace ERMS.Application.Common.Exceptions
{
    /// <summary>Bir iş kuralı ihlal edildiğinde fırlatılır (HTTP 400 üretir).</summary>
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message) { }
    }
}
