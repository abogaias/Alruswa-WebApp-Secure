using System.ComponentModel.DataAnnotations;

namespace Alruswa.WebApp.Models
{
    public class Line
    {
        [Key]
        public int LineId { get; set; }

        [Required(ErrorMessage = "اسم الخط الملاحي مطلوب")]
        [StringLength(100, ErrorMessage = "اسم الخط الملاحي لا يمكن أن يتجاوز 100 حرف")]
        [Display(Name = "اسم الخط الملاحي (إنجليزي)")]
        public string LineNameEn { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "اسم الخط الملاحي لا يمكن أن يتجاوز 100 حرف")]
        [Display(Name = "اسم الخط الملاحي (عربي)")]
        public string LineNameAr { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // العلاقات
        public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
    }
}