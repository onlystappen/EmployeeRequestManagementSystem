using System.ComponentModel.DataAnnotations;
using ERMS.Application.DTOs.RequestTypes;

namespace ERMS.Web.Models
{
    public class RequestFormViewModel
    {
        public int? RequestId { get; set; }

        [Required(ErrorMessage = "Talep türü seçiniz.")]
        [Display(Name = "Talep Türü")]
        public int RequestTypeId { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(200)]
        [Display(Name = "Başlık")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Öncelik")]
        public string Priority { get; set; } = "Normal";

        [Display(Name = "Başlangıç Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [Display(Name = "Bitiş Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        [Display(Name = "Tutar")]
        public decimal? Amount { get; set; }

        public List<RequestTypeDto> RequestTypes { get; set; } = new();
    }
}
