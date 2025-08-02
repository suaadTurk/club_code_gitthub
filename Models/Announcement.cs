using System;
using System.Collections.Generic;

namespace Club_App.Models;

public partial class Announcement
{
    public int AnnId { get; set; }

    public string? AnnTitle { get; set; }

    public string? AnnDescription { get; set; }

    public DateOnly? AnnDatePosted { get; set; }

    public int? UserId { get; set; }

    public virtual User? User { get; set; }
}
