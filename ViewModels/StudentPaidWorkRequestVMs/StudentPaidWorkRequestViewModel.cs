using System.ComponentModel.DataAnnotations;

namespace Club_App.ViewModels.StudentPaidWorkRequestVMs
{
    public class StudentPaidWorkRequestViewModel
    {
        public int WorkRequestId { get; set; }

        [Required(ErrorMessage = "Work description is required")]
        [Display(Name = "Work Description")]
        public string WorkDescription { get; set; }

        [Required(ErrorMessage = "Pay amount is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Pay amount must be positive")]
        [Display(Name = "Pay Amount")]
        public decimal WorkPayAmount { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [Display(Name = "First Name")]
        public string StudentFname { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [Display(Name = "Last Name")]
        public string StudentLname { get; set; }

        [Required(ErrorMessage = "Student ID is required")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Student ID must be 10 digits")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "Student ID must be numeric")]
        [Display(Name = "Student ID")]
        public string StudentId { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [Display(Name = "Status")]
        public string Status { get; set; }

        public int UserId { get; set; }
    }
}
