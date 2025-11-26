using System.ComponentModel.DataAnnotations;

namespace Alruswa.WebApp.Models
{
    public class HouseBill
    {
        [Key]
        public int HouseBillId { get; set; }

        [Required(ErrorMessage = "رقم البيان المنزلي مطلوب")]
        [StringLength(255, ErrorMessage = "رقم البيان المنزلي لا يمكن أن يتجاوز 255 حرف")]
        [Display(Name = "رقم البيان المنزلي (HBL)")]
        public string HouseBillNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "الشحنة مطلوبة")]
        [Display(Name = "الشحنة")]
        public int ShipmentId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // العلاقات
        public virtual Shipment Shipment { get; set; }
    }
}