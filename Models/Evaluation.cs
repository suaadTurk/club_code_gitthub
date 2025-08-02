using System;
using System.Collections.Generic;

namespace Club_App.Models;

public partial class Evaluation
{
    public int EvaluationId { get; set; }

    public DateOnly? EvaluationDate { get; set; }

    public decimal? EvaluationScore { get; set; }

    public string? EvaluationLevel { get; set; }

    public int? PlanId { get; set; }

    public int? ActivityId { get; set; }

    public int? UserId { get; set; }

    public virtual Activity? Activity { get; set; }

    public virtual AnnualOperationalPlan? Plan { get; set; }

    public virtual User? User { get; set; }
}
