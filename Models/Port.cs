using System.ComponentModel.DataAnnotations;

namespace Alruswa.WebApp.Models
{
    public class Port
    {
        [Key]
        public int PortId { get; set; }

        [Required(ErrorMessage = "اسم الميناء مطلوب")]
        [StringLength(100, ErrorMessage = "اسم الميناء لا يمكن أن يتجاوز 100 حرف")]
        [Display(Name = "اسم الميناء (إنجليزي)")]
        public string PortNameEn { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "اسم الميناء لا يمكن أن يتجاوز 100 حرف")]
        [Display(Name = "اسم الميناء (عربي)")]
        public string PortNameAr { get; set; } = string.Empty;

        [Required(ErrorMessage = "كود الميناء مطلوب")]
        [StringLength(10, ErrorMessage = "كود الميناء لا يمكن أن يتجاوز 10 أحرف")]
        [Display(Name = "كود الميناء")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "الدولة مطلوبة")]
        [StringLength(50, ErrorMessage = "اسم الدولة لا يمكن أن يتجاوز 50 حرف")]
        [Display(Name = "الدولة")]
        public string Country { get; set; } = string.Empty;

        [Required(ErrorMessage = "نوع الميناء مطلوب")]
        [StringLength(50, ErrorMessage = "نوع الميناء لا يمكن أن يتجاوز 50 حرف")]
        [Display(Name = "نوع الميناء")]
        public string Type { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // العلاقات
        public virtual ICollection<Shipment> LoadingShipments { get; set; } = new List<Shipment>();
        public virtual ICollection<Shipment> TransitShipments { get; set; } = new List<Shipment>();
        public virtual ICollection<Shipment> ArrivalShipments { get; set; } = new List<Shipment>();
    }
}
    
