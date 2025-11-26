using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Alruswa.WebApp.Models
{
    public class PaymentReceipt
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "رقم الإيصال مطلوب")]
        [StringLength(50, ErrorMessage = "رقم الإيصال لا يمكن أن يتجاوز 50 حرف")]
        [Display(Name = "رقم الإيصال")]
        public string ReceiptNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "الفاتورة مطلوبة")]
        [Display(Name = "الفاتورة")]
        public int InvoiceId { get; set; }

        [Required(ErrorMessage = "العميل مطلوب")]
        [Display(Name = "العميل")]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "تاريخ الدفع مطلوب")]
        [Display(Name = "تاريخ الدفع")]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "المبلغ مطلوب")]
        [Range(0.01, double.MaxValue, ErrorMessage = "المبلغ يجب أن يكون أكبر من الصفر")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "المبلغ")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "طريقة الدفع مطلوبة")]
        [StringLength(50, ErrorMessage = "طريقة الدفع لا يمكن أن تتجاوز 50 حرف")]
        [Display(Name = "طريقة الدفع")]
        public string PaymentMethod { get; set; } = "نقدي";

        [StringLength(500, ErrorMessage = "الملاحظات لا يمكن أن تتجاوز 500 حرف")]
        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // التنقل
        public virtual Invoice Invoice { get; set; } = null!;
        public virtual Client Client { get; set; } = null!;

        [Timestamp]
        public byte[]? RowVersion { get; set; }
    }
}