using System;
using System.Collections.Generic;

namespace Club_App.Models;

public partial class SystemAuditLog
{
    public int LogId { get; set; }

    public DateTime? TimeStamp { get; set; }

    public string? ActionType { get; set; }

    public string? ActionDescription { get; set; }

    public int? UserId { get; set; }

    public virtual User? User { get; set; }
}
