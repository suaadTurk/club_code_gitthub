using Club_App.Models;
using Club_App.Validations;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Club_App.ViewModels.ActivityVMS
{
    public class ActivityFormViewModel
    {
        public int ActivityId { get; set; }

        [Required(ErrorMessage = "اسم النشاط مطلوب")]
        [Display(Name = "اسم النشاط")]
        public string ActivityName { get; set; }

        [Required(ErrorMessage = "وصف النشاط مطلوب")]
        [Display(Name = "وصف النشاط")]
        public string ActivityDescription { get; set; }

        [Display(Name = "الفئة المستهدفة")]
        public string TargetGroup { get; set; }

        [Required(ErrorMessage = "تاريخ النشاط مطلوب")]
        [Display(Name = "تاريخ النشاط")]
        [DataType(DataType.Date)]
        public DateTime ActivityDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "نوع النشاط مطلوب")]
        [Display(Name = "نوع النشاط")]
        public string ActivityType { get; set; }

        [Display(Name = "جهة التنفيذ")]
        public string ExcutorOrigin { get; set; }

        public string ActivityRequestStatus { get; set; } = "pending";
        public string ExcutionStatus { get; set; } = "not_started";

        [AllowedExtensions(new string[] { ".jpg", ".jpeg", ".png", ".webp" })]
        [MaxFileSize(2 * 1024 * 1024, ErrorMessage = "يجب أن لا يتجاوز حجم الصورة 2MB")]
        [Display(Name = "صورة النشاط")]
        public IFormFile ActivityImage { get; set; }

        [Required(ErrorMessage = "الخطة التشغيلية مطلوبة")]
        [Display(Name = "الخطة التشغيلية")]
        public int PlanId { get; set; }

        // NO [Required] attribute - this is only used for editing existing activities
        public string ExistingImagePath { get; set; }

        // NO [Required] attribute - this is populated by controller
        public List<AnnualOperationalPlan> Plans { get; set; } = new List<AnnualOperationalPlan>();
    }
}