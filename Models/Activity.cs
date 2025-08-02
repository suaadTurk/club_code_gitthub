using System;
using System.Collections.Generic;

namespace Club_App.Models;

public partial class Activity
{
    public int ActivityId { get; set; }

    public string? ActivityName { get; set; }

    public string? ActivityDescription { get; set; }

    public string? TargetGroup { get; set; }

    public DateOnly? ActivityDate { get; set; }

    public string? ActivityType { get; set; }

    public string? ExcutorOrigin { get; set; }

    public string? ActivityRequestStatus { get; set; }

    public string? ExcutionStatus { get; set; }

    public int? PlanId { get; set; }

    public string? ActivityImage { get; set; }

    public string? ReviewNote { get; set; }

    public virtual ICollection<Achievement> Achievements { get; set; } = new List<Achievement>();

    public virtual ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();

    public virtual AnnualOperationalPlan? Plan { get; set; }

    public virtual ICollection<PostActivityInfo> PostActivityInfos { get; set; } = new List<PostActivityInfo>();
}
