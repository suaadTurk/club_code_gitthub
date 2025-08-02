namespace Club_App.ViewModels.ActivityVMS
{
    public static class ActivityTypes
    {
        public static ActivityTypeInfo GetActivityType(string type)
        {
            return ActivityTypeList.FirstOrDefault(x => x.Type == type);
        }

        public static List<ActivityTypeInfo> ActivityTypeList => new List<ActivityTypeInfo>
        {
            new ActivityTypeInfo { Type = "ورشة عمل", Degrees = new List<decimal> { 20, 40, 60, 80, 100 }, Classes = new List<string> { "A", "B", "C", "D", "E" } },
            new ActivityTypeInfo { Type = "دورة تدريبية", Degrees = new List<decimal> { 25, 50, 75, 100 }, Classes = new List<string> { "A", "B", "C", "D" } },
            // Add other activity types as needed
        };
    }
}
