namespace Club_App.ViewModels.AdminVMs
{
    public class ReportVM
    {
        public int TotalActivities { get; set; }
        public int CompletedActivities { get; set; }
        public int CompletionRate { get; set; }
        public List<TopClubVM> TopClubs { get; set; }
        public List<ActivityTypeCountVM> ActivityTypes { get; set; }
        public List<MonthlyStatVM> MonthlyStats { get; set; }
    }
}
