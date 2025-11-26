using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Alruswa.WebApp.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم العميل (عربي) مطلوب")]
        [StringLength(100, ErrorMessage = "الاسم العربي لا يمكن أن يتجاوز 100 حرف")]
        [Display(Name = "الاسم (عربي)")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "اسم العميل (إنجليزي) مطلوب")]
        [StringLength(100, ErrorMessage = "الاسم الإنجليزي لا يمكن أن يتجاوز 100 حرف")]
        [Display(Name = "الاسم (إنجليزي)")]
        public string NameEn { get; set; } = string.Empty;

        [Required(ErrorMessage = "نوع العميل مطلوب")]
        [StringLength(50, ErrorMessage = "النوع لا يمكن أن يتجاوز 50 حرف")]
        [Display(Name = "نوع العميل")]
        public string Type { get; set; } = string.Empty;

        [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
        [StringLength(20, ErrorMessage = "رقم الهاتف لا يمكن أن يتجاوز 20 رقم")]
        [Display(Name = "رقم الهاتف")]
        public string? Phone { get; set; }

        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        [StringLength(100, ErrorMessage = "البريد الإلكتروني لا يمكن أن يتجاوز 100 حرف")]
        [Display(Name = "البريد الإلكتروني")]
        public string? Email { get; set; }

        [StringLength(500, ErrorMessage = "العنوان لا يمكن أن يتجاوز 500 حرف")]
        [Display(Name = "العنوان")]
        public string? Address { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "حد الائتمان يجب أن يكون قيمة موجبة")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "حد الائتمان")]
        public decimal CreditLimit { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // التنقل
        public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

        [Timestamp]
        public byte[]? RowVersion { get; set; }
    }
}