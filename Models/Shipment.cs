using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Alruswa.WebApp.Models
{
    public class Shipment
    {
        [Key]
        public int ShipmentId { get; set; }

        [Required(ErrorMessage = "المورد مطلوب")]
        [Display(Name = "المورد")]
        public int SupplierId { get; set; }

        [Required(ErrorMessage = "ميناء التحميل مطلوب")]
        [Display(Name = "ميناء التحميل")]
        public int LoadingPortId { get; set; }

        [Display(Name = "ميناء العبور")]
        public int? TransitPortId { get; set; }

        [Required(ErrorMessage = "ميناء الوصول مطلوب")]
        [Display(Name = "ميناء الوصول")]
        public int ArrivalPortId { get; set; }

        [Required(ErrorMessage = "السفينة مطلوبة")]
        [Display(Name = "السفينة")]
        public int VesselId { get; set; }

        [Required(ErrorMessage = "الوكيل مطلوب")]
        [Display(Name = "الوكيل")]
        public int AgentId { get; set; }

        [Required(ErrorMessage = "الخط الملاحي مطلوب")]
        [Display(Name = "الخط الملاحي")]
        public int LineId { get; set; }

        [Required(ErrorMessage = "العميل مطلوب")]
        [Display(Name = "العميل")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "تاريخ الوصول المتوقع مطلوب")]
        [Display(Name = "تاريخ الوصول المتوقع")]
        public DateTime ExpectedArrivalDate { get; set; }

        [Required(ErrorMessage = "رقم البيان الرئيسي مطلوب")]
        [StringLength(255, ErrorMessage = "رقم البيان الرئيسي لا يمكن أن يتجاوز 255 حرف")]
        [Display(Name = "رقم البيان الرئيسي (MBL)")]
        public string MasterBillNo { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // العلاقات
        public virtual Supplier Supplier { get; set; }
        public virtual Port LoadingPort { get; set; }
        public virtual Port TransitPort { get; set; }
        public virtual Port ArrivalPort { get; set; }
        public virtual Vessel Vessel { get; set; }
        public virtual Agent Agent { get; set; }
        public virtual Line Line { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual ICollection<HouseBill> HouseBills { get; set; } = new List<HouseBill>();

        // إزالة الدالة المؤقتاً لتجنب الأخطاء
        // public static bool ValidatePortId(int portId, AppDbContext context)
        // {
        //     return context.Ports.Any(p => p.PortId == portId);
        // }
    }
}