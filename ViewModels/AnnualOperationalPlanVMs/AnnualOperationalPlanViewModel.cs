using Club_App.Models;
using System.ComponentModel.DataAnnotations;

namespace Club_App.ViewModels.AnnualOperationalPlanVMs
{
    public class AnnualOperationalPlanViewModel
    {
        public int PlanId { get; set; }

        [Required(ErrorMessage = "العام الأكاديمي مطلوب")]
        [Display(Name = "العام الأكاديمي")]
        public string AcademicYear { get; set; }

        [Required(ErrorMessage = "تاريخ التقديم مطلوب")]
        [DataType(DataType.Date)]
        [Display(Name = "تاريخ التقديم")]
        public DateOnly DateSubmitted { get; set; }

        [Required(ErrorMessage = "النادي مطلوب")]
        [Display(Name = "النادي")]
        public int? ClubId { get; set; }

        public string ClubName { get; set; } = string.Empty;

        public IEnumerable<Club> Clubs { get; set; } = new List<Club>();
    }
}