using Club_App.Models;

namespace Club_App.ViewModels.AdminVMs
{
    public class DashboardVM
    {
        public int AchievementsCount { get; set; }
        public int ScheduledActivitiesCount { get; set; }
        public int StudentOperationsCount { get; set; }

        public BestClubVM BestClub { get; set; }
        public List<ActivityChartVM> ActivityChartData { get; set; }
        public List<ActivityEvaluationVM> ActivityEvaluations { get; set; }
        public List<RecentActivityVM> RecentActivities { get; set; } // Changed from List<Activity>
        public List<ClubProgressVM> ClubProgress { get; set; }
        public List<UpcomingActivityVM> UpcomingActivities { get; set; }

        public User CurrentUser { get; set; }
    }

}
