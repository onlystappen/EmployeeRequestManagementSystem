namespace ERMS.Domain.Entities
{
    /// <summary>Bir talep türünü (İzin, Masraf, Donanım, Genel, vb.) temsil eder.</summary>
    public class RequestType
    {
        public int RequestTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        /// <summary>Bu türdeki bir talep gönderildiğinde onay sürecine girip girmeyeceği.</summary>
        public bool RequiresApproval { get; set; } = true;

        /// <summary>Pasife alınan türler yeni talep oluştururken seçenek olarak sunulmaz.</summary>
        public bool IsActive { get; set; } = true;

        public ICollection<Request> Requests { get; set; } = new List<Request>();
    }
}
