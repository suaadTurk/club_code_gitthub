using Club_App.Models;

namespace Club_App.ViewModels.WebsiteVMs
{
    public class ClubsViewModel
    {
        public Dictionary<string, List<Club>> Clubs { get; set; }
        public string Search { get; set; }
    }
}
