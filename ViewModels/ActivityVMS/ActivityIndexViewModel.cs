using Club_App.Models;

namespace Club_App.ViewModels.ActivityVMS
{
    public class ActivityIndexViewModel
    {
        public List<Activity> Activities { get; set; } = new List<Activity>();
        public List<AnnualOperationalPlan> Plans { get; set; } = new List<AnnualOperationalPlan>();
        public List<Club> Clubs { get; set; } = new List<Club>();
        public int? SelectedPlanId { get; set; }
        public int? SelectedClubId { get; set; }

        public List<Activity> CompletedActivities =>
            Activities?.Where(a => a.ExcutionStatus == "completed").ToList() ?? new List<Activity>();
    }
}
