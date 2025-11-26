using System.ComponentModel.DataAnnotations;

namespace Alruswa.WebApp.Models
{
    public class Vessel
    {
        [Key]
        public int VesselId { get; set; }

        [Required(ErrorMessage = "اسم السفينة مطلوب")]
        [StringLength(100, ErrorMessage = "اسم السفينة لا يمكن أن يتجاوز 100 حرف")]
        [Display(Name = "اسم السفينة (إنجليزي)")]
        public string VesselNameEn { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "اسم السفينة لا يمكن أن يتجاوز 100 حرف")]
        [Display(Name = "اسم السفينة (عربي)")]
        public string VesselNameAr { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // العلاقات
        public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
    }
}