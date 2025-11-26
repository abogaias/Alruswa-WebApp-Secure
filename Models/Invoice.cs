using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Alruswa.WebApp.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "رقم الفاتورة مطلوب")]
        [StringLength(50, ErrorMessage = "رقم الفاتورة لا يمكن أن يتجاوز 50 حرف")]
        [Display(Name = "رقم الفاتورة")]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "العميل مطلوب")]
        [Display(Name = "العميل")]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "تاريخ الفاتورة مطلوب")]
        [Display(Name = "تاريخ الفاتورة")]
        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "تاريخ الاستحقاق مطلوب")]
        [Display(Name = "تاريخ الاستحقاق")]
        public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(30);

        [Required(ErrorMessage = "المبلغ مطلوب")]
        [Range(0.01, double.MaxValue, ErrorMessage = "المبلغ يجب أن يكون أكبر من الصفر")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "المبلغ")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "المبلغ المدفوع")]
        public decimal PaidAmount { get; set; }

        [Required(ErrorMessage = "الحالة مطلوبة")]
        [StringLength(50, ErrorMessage = "الحالة لا يمكن أن تتجاوز 50 حرف")]
        [Display(Name = "الحالة")]
        public string Status { get; set; } = "غير مدفوعة";

        [StringLength(1000, ErrorMessage = "الملاحظات لا يمكن أن تتجاوز 1000 حرف")]
        [Display(Name = "الملاحظات")]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // التنقل
        public virtual Client Client { get; set; } = null!;
        public virtual ICollection<PaymentReceipt> PaymentReceipts { get; set; } = new List<PaymentReceipt>();

        [Timestamp]
        public byte[]? RowVersion { get; set; }

        // خاصية محسوبة
        [NotMapped]
        public decimal RemainingAmount => Amount - PaidAmount;

        [NotMapped]
        public bool IsOverdue => DueDate < DateTime.UtcNow && Status != "مدفوعة";
    }
}