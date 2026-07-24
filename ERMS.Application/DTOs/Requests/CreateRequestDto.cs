using System.ComponentModel.DataAnnotations;

namespace ERMS.Application.DTOs.Requests
{
    public class CreateRequestDto
    {
        [Required(ErrorMessage = "Talep türü zorunludur.")]
        public int RequestTypeId { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        public string Description { get; set; } = string.Empty;

        public string Priority { get; set; } = "Normal";

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? Amount { get; set; }

        /// <summary>true ise talep Draft olarak kaydedilir, false ise gönderilir (submit).</summary>
        public bool SaveAsDraft { get; set; } = false;
    }
}
