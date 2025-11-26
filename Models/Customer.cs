using System.ComponentModel.DataAnnotations;

namespace Alruswa.WebApp.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "اسم العميل مطلوب")]
        [StringLength(100, ErrorMessage = "اسم العميل لا يمكن أن يتجاوز 100 حرف")]
        [Display(Name = "اسم العميل (إنجليزي)")]
        public string CustomerNameEn { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "اسم العميل لا يمكن أن يتجاوز 100 حرف")]
        [Display(Name = "اسم العميل (عربي)")]
        public string CustomerNameAr { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // العلاقات
        public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
    }
}