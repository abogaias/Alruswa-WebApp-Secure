using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Alruswa.WebApp.Models
{
    public class LocalCharge
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الشحنة مطلوبة")]
        [Display(Name = "الشحنة")]
        public int ShipmentId { get; set; }

        [Required(ErrorMessage = "وصف التكلفة مطلوب")]
        [StringLength(200, ErrorMessage = "وصف التكلفة لا يمكن أن يتجاوز 200 حرف")]
        [Display(Name = "وصف التكلفة")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "المبلغ مطلوب")]
        [Range(0, double.MaxValue, ErrorMessage = "المبلغ يجب أن يكون قيمة موجبة")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "المبلغ")]
        public decimal Amount { get; set; }

        [StringLength(50, ErrorMessage = "العملة لا يمكن أن تتجاوز 50 حرف")]
        [Display(Name = "العملة")]
        public string Currency { get; set; } = "SAR";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // التنقل
        public virtual Shipment Shipment { get; set; } = null!;

        [Timestamp]
        public byte[]? RowVersion { get; set; }
    }
}