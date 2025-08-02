using System;
using System.Collections.Generic;

namespace Club_App.Models;

public partial class PostActivityInfo
{
    public int PostActId { get; set; }

    public string? PostActDescription { get; set; }

    public int? NumberOfAttendees { get; set; }

    public string? PostActImages { get; set; }

    public int? ActivityId { get; set; }

    public virtual Activity? Activity { get; set; }
}
