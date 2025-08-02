using System;
using System.Collections.Generic;

namespace Club_App.Models;

public partial class Club
{
    public int ClubId { get; set; }

    public string? ClubName { get; set; }

    public string? ClubDescription { get; set; }

    public string? ClubType { get; set; }

    public string? ClubImage { get; set; }

    public virtual ICollection<AnnualOperationalPlan> AnnualOperationalPlans { get; set; } = new List<AnnualOperationalPlan>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public virtual ICollection<Achievement> Achievements { get; set; }
    public virtual ICollection<Evaluation> Evaluations { get; set; }
    public virtual ICollection<StudentPaidWorkRequest> StudentPaidWorkRequests { get; set; }
}
