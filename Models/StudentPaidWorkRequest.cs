using System;
using System.Collections.Generic;

namespace Club_App.Models;

public partial class StudentPaidWorkRequest
{
    public int WorkRequestId { get; set; }

    public string? WorkDescription { get; set; }

    public decimal? WorkPayAmount { get; set; }

    public string? StudentFname { get; set; }

    public string? StudentLname { get; set; }

    public string? StudentId { get; set; }

    public string? Status { get; set; }

    public int? UserId { get; set; }

    public virtual User? User { get; set; }
}
