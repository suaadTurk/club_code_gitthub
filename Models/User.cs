using System;
using System.Collections.Generic;

namespace Club_App.Models;

public partial class User
{
    public int UserId { get; set; }

    public string? UserFname { get; set; }

    public string? UserLname { get; set; }

    public string? UserEmail { get; set; }

    public string? UserPhoneNumber { get; set; }

    public int? UserRoleId { get; set; }

    public int? ClubId { get; set; }

    public string? Password { get; set; }

    public virtual ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();

    public virtual Club? Club { get; set; }

    public virtual ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();

    public virtual ICollection<StudentPaidWorkRequest> StudentPaidWorkRequests { get; set; } = new List<StudentPaidWorkRequest>();

    public virtual ICollection<SystemAuditLog> SystemAuditLogs { get; set; } = new List<SystemAuditLog>();

    public virtual UserRole? UserRole { get; set; }
}
