using System;
using System.Collections.Generic;

namespace Club_App.Models;

public partial class AnnualOperationalPlan
{
    public int PlanId { get; set; }

    public DateOnly? DateSubmitted { get; set; }

    public string? AcademicYear { get; set; }

    public int? ClubId { get; set; }

    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();

    public virtual Club? Club { get; set; }

    public virtual ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
}
