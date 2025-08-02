using Club_App.Models;

namespace Club_App.ViewModels.WebsiteVMs
{
    public class WebsiteHomeViewModel
    {
        public List<Activity> LatestActivities { get; set; }
        public List<Announcement> Announcements { get; set; }
        public List<AchievementWithClub> Achievements { get; set; } // Changed
        public dynamic Stats { get; set; }
    }
}
