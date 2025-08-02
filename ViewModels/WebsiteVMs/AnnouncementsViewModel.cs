using Club_App.Models;

namespace Club_App.ViewModels.WebsiteVMs
{
    public class AnnouncementsViewModel
    {
        public List<Announcement> Announcements { get; set; }
        public string Search { get; set; }
    }
}
