using Club_App.Validations;
using System.ComponentModel.DataAnnotations;

namespace Club_App.ViewModels.ActivityVMS
{
    public class PostActivityInfoViewModel
    {
        public int ActivityId { get; set; }
        public string PostActDescription { get; set; }

        [Required(ErrorMessage = "Number of attendees is required")]
        public int NumberOfAttendees { get; set; }

        [AllowedExtensions(new string[] { ".jpg", ".jpeg", ".png", ".webp" })]
        public IFormFile PostActImages { get; set; }
    }
}
