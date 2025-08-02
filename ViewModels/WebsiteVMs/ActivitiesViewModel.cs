using Club_App.Models;

namespace Club_App.ViewModels.WebsiteVMs
{
    public class ActivitiesViewModel
    {
        public List<Activity> Activities { get; set; }
        public string Search { get; set; }
        public string Filter { get; set; }
    }
}
