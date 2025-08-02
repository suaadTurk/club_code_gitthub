using System;
using System.Collections.Generic;
using Club_App.Models;
using Microsoft.EntityFrameworkCore;

namespace Club_App.ApplicationDbContext;

public partial class ClubDbContext : DbContext
{
    public ClubDbContext()
    {
    }

    public ClubDbContext(DbContextOptions<ClubDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Achievement> Achievements { get; set; }

    public virtual DbSet<Activity> Activities { get; set; }

    public virtual DbSet<Announcement> Announcements { get; set; }

    public virtual DbSet<AnnualOperationalPlan> AnnualOperationalPlans { get; set; }

    public virtual DbSet<Club> Clubs { get; set; }

    public virtual DbSet<Evaluation> Evaluations { get; set; }

    public virtual DbSet<PostActivityInfo> PostActivityInfos { get; set; }

    public virtual DbSet<StudentPaidWorkRequest> StudentPaidWorkRequests { get; set; }

    public virtual DbSet<SystemAuditLog> SystemAuditLogs { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=club;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Achievement>(entity =>
        {
            entity.HasKey(e => e.AchievementId).HasName("PK__Achievem__9E54046679C07791");

            entity.ToTable("Achievement");

            entity.Property(e => e.AchievementId).HasColumnName("achievementID");
            entity.Property(e => e.AchievedBy)
                .HasMaxLength(100)
                .HasColumnName("achievedBy");
            entity.Property(e => e.AchievementDate).HasColumnName("achievementDate");
            entity.Property(e => e.AchievementDescription).HasColumnName("achievementDescription");
            entity.Property(e => e.ActivityId).HasColumnName("activityID");
            entity.Property(e => e.Award)
                .HasMaxLength(100)
                .HasColumnName("award");
            entity.Property(e => e.AwardLevel)
                .HasMaxLength(50)
                .HasColumnName("awardLevel");
            entity.Property(e => e.ClubId).HasColumnName("clubID");

            entity.HasOne(d => d.Activity).WithMany(p => p.Achievements)
                .HasForeignKey(d => d.ActivityId)
                .HasConstraintName("FK_Achievement_Activity");
        });

        modelBuilder.Entity<Activity>(entity =>
        {
            entity.HasKey(e => e.ActivityId).HasName("PK__Activity__0FC9CBCC18C24E73");

            entity.ToTable("Activity");

            entity.Property(e => e.ActivityId).HasColumnName("activityID");
            entity.Property(e => e.ActivityDate).HasColumnName("activityDate");
            entity.Property(e => e.ActivityDescription).HasColumnName("activityDescription");
            entity.Property(e => e.ActivityImage)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("activityImage");
            entity.Property(e => e.ActivityName)
                .HasMaxLength(100)
                .HasColumnName("activityName");
            entity.Property(e => e.ActivityRequestStatus)
                .HasMaxLength(50)
                .HasColumnName("activityRequestStatus");
            entity.Property(e => e.ActivityType)
                .HasMaxLength(50)
                .HasColumnName("activityType");
            entity.Property(e => e.ExcutionStatus)
                .HasMaxLength(50)
                .HasColumnName("excutionStatus");
            entity.Property(e => e.ExcutorOrigin)
                .HasMaxLength(100)
                .HasColumnName("excutorOrigin");
            entity.Property(e => e.PlanId).HasColumnName("planID");
            entity.Property(e => e.TargetGroup)
                .HasMaxLength(100)
                .HasColumnName("targetGroup");

            entity.HasOne(d => d.Plan).WithMany(p => p.Activities)
                .HasForeignKey(d => d.PlanId)
                .HasConstraintName("FK_Activity_AnnualOperationalPlan");
        });

        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.HasKey(e => e.AnnId).HasName("PK__Announce__857447A9BF2F20A6");

            entity.ToTable("Announcement");

            entity.Property(e => e.AnnId).HasColumnName("annID");
            entity.Property(e => e.AnnDatePosted).HasColumnName("annDatePosted");
            entity.Property(e => e.AnnDescription).HasColumnName("annDescription");
            entity.Property(e => e.AnnTitle)
                .HasMaxLength(150)
                .HasColumnName("annTitle");
            entity.Property(e => e.UserId).HasColumnName("userID");

            entity.HasOne(d => d.User).WithMany(p => p.Announcements)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Announcement_User");
        });

        modelBuilder.Entity<AnnualOperationalPlan>(entity =>
        {
            entity.HasKey(e => e.PlanId).HasName("PK__AnnualOp__A2942D18B1532D5E");

            entity.ToTable("AnnualOperationalPlan");

            entity.Property(e => e.PlanId).HasColumnName("planID");
            entity.Property(e => e.AcademicYear)
                .HasMaxLength(20)
                .HasColumnName("academicYear");
            entity.Property(e => e.ClubId).HasColumnName("clubID");
            entity.Property(e => e.DateSubmitted).HasColumnName("dateSubmitted");

            entity.HasOne(d => d.Club).WithMany(p => p.AnnualOperationalPlans)
                .HasForeignKey(d => d.ClubId)
                .HasConstraintName("FK_AnnualOperationalPlan_Club");
        });

        modelBuilder.Entity<Club>(entity =>
        {
            entity.HasKey(e => e.ClubId).HasName("PK__Club__DF4AEA9232CBF5AC");

            entity.ToTable("Club");

            entity.Property(e => e.ClubId).HasColumnName("clubID");
            entity.Property(e => e.ClubDescription).HasColumnName("clubDescription");
            entity.Property(e => e.ClubImage)
                .HasMaxLength(255)
                .HasColumnName("clubImage");
            entity.Property(e => e.ClubName)
                .HasMaxLength(100)
                .HasColumnName("clubName");
            entity.Property(e => e.ClubType)
                .HasMaxLength(50)
                .HasColumnName("clubType");
        });

        modelBuilder.Entity<Evaluation>(entity =>
        {
            entity.HasKey(e => e.EvaluationId).HasName("PK__Evaluati__053C90DBEF79773E");

            entity.ToTable("Evaluation");

            entity.Property(e => e.EvaluationId).HasColumnName("evaluationID");
            entity.Property(e => e.ActivityId).HasColumnName("activityID");
            entity.Property(e => e.EvaluationDate).HasColumnName("evaluationDate");
            entity.Property(e => e.EvaluationLevel)
                .HasMaxLength(50)
                .HasColumnName("evaluationLevel");
            entity.Property(e => e.EvaluationScore)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("evaluationScore");
            entity.Property(e => e.PlanId).HasColumnName("planID");
            entity.Property(e => e.UserId).HasColumnName("userID");

            entity.HasOne(d => d.Activity).WithMany(p => p.Evaluations)
                .HasForeignKey(d => d.ActivityId)
                .HasConstraintName("FK_Evaluation_Activity");

            entity.HasOne(d => d.Plan).WithMany(p => p.Evaluations)
                .HasForeignKey(d => d.PlanId)
                .HasConstraintName("FK_Evaluation_AnnualOperationalPlan");

            entity.HasOne(d => d.User).WithMany(p => p.Evaluations)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Evaluation_User");
        });

        modelBuilder.Entity<PostActivityInfo>(entity =>
        {
            entity.HasKey(e => e.PostActId).HasName("PK__PostActi__E76491EC8D2FD3FF");

            entity.ToTable("PostActivityInfo");

            entity.Property(e => e.PostActId).HasColumnName("postActID");
            entity.Property(e => e.ActivityId).HasColumnName("activityID");
            entity.Property(e => e.NumberOfAttendees).HasColumnName("numberOfAttendees");
            entity.Property(e => e.PostActDescription).HasColumnName("postActDescription");
            entity.Property(e => e.PostActImages).HasColumnName("postActImages");

            entity.HasOne(d => d.Activity).WithMany(p => p.PostActivityInfos)
                .HasForeignKey(d => d.ActivityId)
                .HasConstraintName("FK_PostActivityInfo_Activity");
        });

        modelBuilder.Entity<StudentPaidWorkRequest>(entity =>
        {
            entity.HasKey(e => e.WorkRequestId).HasName("PK__StudentP__0F2FE2DA4D37914B");

            entity.ToTable("StudentPaidWorkRequest");

            entity.Property(e => e.WorkRequestId).HasColumnName("workRequestID");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");
            entity.Property(e => e.StudentFname)
                .HasMaxLength(100)
                .HasColumnName("studentFName");
            entity.Property(e => e.StudentId)
                .HasMaxLength(50)
                .HasColumnName("studentID");
            entity.Property(e => e.StudentLname)
                .HasMaxLength(100)
                .HasColumnName("studentLName");
            entity.Property(e => e.UserId).HasColumnName("userID");
            entity.Property(e => e.WorkDescription).HasColumnName("workDescription");
            entity.Property(e => e.WorkPayAmount)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("workPayAmount");

            entity.HasOne(d => d.User).WithMany(p => p.StudentPaidWorkRequests)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_StudentPaidWorkRequest_User");
        });

        modelBuilder.Entity<SystemAuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__SystemAu__7839F62D38C4E030");

            entity.ToTable("SystemAuditLog");

            entity.Property(e => e.LogId).HasColumnName("logID");
            entity.Property(e => e.ActionDescription).HasColumnName("actionDescription");
            entity.Property(e => e.ActionType)
                .HasMaxLength(50)
                .HasColumnName("actionType");
            entity.Property(e => e.TimeStamp)
                .HasColumnType("datetime")
                .HasColumnName("timeStamp");
            entity.Property(e => e.UserId).HasColumnName("userID");

            entity.HasOne(d => d.User).WithMany(p => p.SystemAuditLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_SystemAuditLog_User");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__CB9A1CDF7EEE60BC");

            entity.ToTable("User");

            entity.Property(e => e.UserId).HasColumnName("userID");
            entity.Property(e => e.ClubId).HasColumnName("clubID");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.UserEmail)
                .HasMaxLength(150)
                .HasColumnName("userEmail");
            entity.Property(e => e.UserFname)
                .HasMaxLength(100)
                .HasColumnName("userFName");
            entity.Property(e => e.UserLname)
                .HasMaxLength(100)
                .HasColumnName("userLName");
            entity.Property(e => e.UserPhoneNumber)
                .HasMaxLength(20)
                .HasColumnName("userPhoneNumber");
            entity.Property(e => e.UserRoleId).HasColumnName("userRoleID");

            entity.HasOne(d => d.Club)
                .WithMany(p => p.Users)
                .HasForeignKey(d => d.ClubId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_User_Club");

            //entity.HasOne(d => d.Club)
            //   .WithMany() // Since Club doesn't have a Users collection
            //   .HasForeignKey(d => d.ClubId)
            //   .HasConstraintName("FK_User_Club") // Matches the constraint you added
            //   .OnDelete(DeleteBehavior.SetNull); // Or your preferred delete behavior

            entity.HasOne(d => d.UserRole)
                .WithMany(p => p.Users)
                .HasForeignKey(d => d.UserRoleId)
                .HasConstraintName("FK_User_UserRole");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.UserRoleId).HasName("PK__UserRole__CD3149ACCD38F344");

            entity.ToTable("UserRole");

            entity.Property(e => e.UserRoleId).HasColumnName("userRoleID");
            entity.Property(e => e.UserRole1)
                .HasMaxLength(100)
                .HasColumnName("userRole");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
