using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Club_App.ViewModels.ClubVMs
{
    public class ClubViewModel
    {
        public int ClubId { get; set; }

        [Required(ErrorMessage = "اسم النادي مطلوب")]
        [StringLength(255, ErrorMessage = "اسم النادي لا يمكن أن يتجاوز 255 حرف")]
        [Display(Name = "اسم النادي")]
        public string ClubName { get; set; }

        [Display(Name = "وصف النادي")]
        public string ClubDescription { get; set; }

        [Required(ErrorMessage = "نوع النادي مطلوب")]
        [Display(Name = "نوع النادي")]
        public string ClubType { get; set; }

        // No validation attributes for image fields - they are optional
        [Display(Name = "صورة النادي")]
        public string ClubImage { get; set; }

        [Display(Name = "تحميل صورة")]
        public IFormFile ClubImageFile { get; set; }

        // This property should not be validated as it's populated by the controller
        public SelectList ClubTypes { get; set; }
    }
}