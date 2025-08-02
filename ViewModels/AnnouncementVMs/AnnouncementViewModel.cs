using System.ComponentModel.DataAnnotations;

namespace Club_App.ViewModels.AnnouncementVMs
{
    public class AnnouncementViewModel
    {
        public int AnnId { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(200, ErrorMessage = "العنوان لا يجب أن يتجاوز 200 حرف")]
        [Display(Name = "العنوان")]
        public string AnnTitle { get; set; }

        [Required(ErrorMessage = "الوصف مطلوب")]
        [StringLength(1000, ErrorMessage = "الوصف لا يجب أن يتجاوز 1000 حرف")]
        [Display(Name = "الوصف")]
        public string AnnDescription { get; set; }

        [Required(ErrorMessage = "تاريخ النشر مطلوب")]
        [Display(Name = "تاريخ النشر")]
        public DateOnly AnnDatePosted { get; set; }

        [Display(Name = "الناشر")]
        public string? UserName { get; set; }
    }
}
