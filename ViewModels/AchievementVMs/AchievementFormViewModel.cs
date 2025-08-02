using Club_App.Models;
using System.ComponentModel.DataAnnotations;

namespace Club_App.ViewModels.AchievementVMs
{
    public class AchievementFormViewModel
    {
        public int AchievementId { get; set; }

        [Required(ErrorMessage = "تاريخ الإنجاز مطلوب")]
        public DateOnly AchievementDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        [Required(ErrorMessage = "وصف الإنجاز مطلوب")]
        public string AchievementDescription { get; set; }

        [Required(ErrorMessage = "الجائزة مطلوبة")]
        public string Award { get; set; }

        [Required(ErrorMessage = "اسم المحقق مطلوب")]
        public string AchievedBy { get; set; }

        [Required(ErrorMessage = "مستوى الجائزة مطلوب")]
        public string AwardLevel { get; set; }

        [Required(ErrorMessage = "النادي مطلوب")]
        [Display(Name = "النادي")]
        public int ClubId { get; set; }

        [Required(ErrorMessage = "النشاط مطلوب")]
        [Display(Name = "النشاط")]
        public int ActivityId { get; set; }

        public List<Club> Clubs { get; set; } = new List<Club>();
        public List<Activity> Activities { get; set; } = new List<Activity>();
    }
}