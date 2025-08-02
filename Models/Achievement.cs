using System;
using System.Collections.Generic;

namespace Club_App.Models;

public partial class Achievement
{
    public int AchievementId { get; set; }

    public DateOnly? AchievementDate { get; set; }

    public string? AchievementDescription { get; set; }

    public string? Award { get; set; }

    public string? AchievedBy { get; set; }

    public string? AwardLevel { get; set; }

    public int? ClubId { get; set; }

    public int? ActivityId { get; set; }

    public virtual Activity? Activity { get; set; }
}
