using System.ComponentModel.DataAnnotations;

namespace Alruswa.WebApp.Models
{
    public class Agent
    {
        [Key]
        public int AgentId { get; set; }

        [Required(ErrorMessage = "اسم الوكيل مطلوب")]
        [StringLength(100, ErrorMessage = "اسم الوكيل لا يمكن أن يتجاوز 100 حرف")]
        [Display(Name = "اسم الوكيل (إنجليزي)")]
        public string AgentNameEn { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "اسم الوكيل لا يمكن أن يتجاوز 100 حرف")]
        [Display(Name = "اسم الوكيل (عربي)")]
        public string AgentNameAr { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // العلاقات
        public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
    }
}