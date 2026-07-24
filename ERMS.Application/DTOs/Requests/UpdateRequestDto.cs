namespace ERMS.Application.DTOs.Requests
{
    public class UpdateRequestDto
    {
        public int RequestTypeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Priority { get; set; } = "Normal";
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? Amount { get; set; }

        /// <summary>true ise taslak olarak kalır, false ise gönderilir (submit).</summary>
        public bool SaveAsDraft { get; set; } = true;
    }
}
