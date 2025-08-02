using BCrypt.Net;
using Club_App.ApplicationDbContext;
using Club_App.Models;
using Club_App.ViewModels.AdminVMs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace Club_App.Controllers
{
    [Authorize] // Require authentication for all actions
    public class AdminController : Controller
    {
        private readonly ClubDbContext _context;

        public AdminController(ClubDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var user = await _context.Users.Include(u => u.UserRole).FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                await HttpContext.SignOutAsync();
                return RedirectToAction("Login", "Auth");
            }

            // Create dashboard that works for all roles - load all data for everyone
            var vm = new DashboardVM();

            // Load summary counts for all users
            vm.AchievementsCount = await _context.Achievements.CountAsync();
            vm.ScheduledActivitiesCount = await _context.Activities
                .CountAsync(a => a.ExcutionStatus == "not_started");
            vm.StudentOperationsCount = await _context.StudentPaidWorkRequests.CountAsync();

            // Load best club data for all users
            vm.BestClub = await _context.Clubs
                .Select(c => new BestClubVM
                {
                    ClubName = c.ClubName,
                    Score = _context.Evaluations
                        .Where(e => _context.Activities
                            .Where(a => a.PlanId == e.PlanId)
                            .Any(a => _context.AnnualOperationalPlans
                                .Where(p => p.PlanId == a.PlanId)
                                .Any(p => p.ClubId == c.ClubId)))
                        .Sum(e => (decimal?)e.EvaluationScore) ?? 0m
                })
                .OrderByDescending(x => x.Score)
                .FirstOrDefaultAsync();

            // Load activity chart data for all users
            vm.ActivityChartData = await GetActivityChartDataAsync();

            // Load activity evaluations for all users
            vm.ActivityEvaluations = await _context.Activities
                .Include(a => a.Evaluations)
                .Select(a => new ActivityEvaluationVM
                {
                    Label = a.ActivityName,
                    Score = a.Evaluations.Sum(e => e.EvaluationScore) ?? 0m
                })
                .ToListAsync();

            // Load club progress for all users
            vm.ClubProgress = await GetClubProgressAsync();

            // Common data for all users
            vm.RecentActivities = await _context.Activities
                .OrderByDescending(a => a.ActivityDate)
                .Take(5)
                .Select(a => new RecentActivityVM
                {
                    ActivityName = a.ActivityName,
                    ActivityDate = a.ActivityDate.HasValue ?
                        new DateTime(a.ActivityDate.Value.Year, a.ActivityDate.Value.Month, a.ActivityDate.Value.Day) :
                        DateTime.MinValue,
                    ActivityType = a.ActivityType
                })
                .ToListAsync();

            vm.UpcomingActivities = await _context.Activities
                .Where(a => a.ActivityDate.HasValue &&
                           a.ActivityDate.Value > DateOnly.FromDateTime(DateTime.Today))
                .OrderBy(a => a.ActivityDate)
                .Take(5)
                .Select(a => new UpcomingActivityVM
                {
                    ActivityName = a.ActivityName,
                    ActivityDate = a.ActivityDate.HasValue ?
                        new DateTime(a.ActivityDate.Value.Year, a.ActivityDate.Value.Month, a.ActivityDate.Value.Day) :
                        DateTime.MinValue
                })
                .ToListAsync();

            vm.CurrentUser = user;

            return View("~/Views/Dashboard/Dashboard.cshtml", vm);
        }

        private async Task<List<ActivityChartVM>> GetActivityChartDataAsync()
        {
            var stats = await _context.Activities
                .GroupBy(a => a.ActivityType)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToListAsync();

            var total = stats.Sum(s => s.Count);
            if (total == 0) return new List<ActivityChartVM>();

            return stats.Select(s => new ActivityChartVM
            {
                Label = s.Type,
                Count = s.Count,
                Percentage = Math.Round((s.Count / (double)total) * 100, 1)
            }).ToList();
        }

        private async Task<List<ClubProgressVM>> GetClubProgressAsync()
        {
            var clubStats = await _context.Clubs
                .Select(c => new
                {
                    ClubId = c.ClubId,
                    ClubName = c.ClubName,
                    TotalActivities = _context.Activities
                        .Where(a => _context.AnnualOperationalPlans
                            .Any(p => p.PlanId == a.PlanId && p.ClubId == c.ClubId))
                        .Count(),
                    EvaluatedActivities = _context.Activities
                        .Where(a => _context.AnnualOperationalPlans
                            .Any(p => p.PlanId == a.PlanId && p.ClubId == c.ClubId) &&
                            a.Evaluations.Any())
                        .Count()
                })
                .ToListAsync();

            return clubStats
                .Select(c => new ClubProgressVM
                {
                    ClubName = c.ClubName,
                    Percentage = c.TotalActivities > 0
                        ? Math.Round((c.EvaluatedActivities / (double)c.TotalActivities) * 100, 1)
                        : 0.0
                })
                .OrderByDescending(c => c.Percentage)
                .Take(8)
                .ToList();
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                await HttpContext.SignOutAsync();
                return RedirectToAction("Login", "Auth");
            }

            var vm = new ProfileVM
            {
                UserId = user.UserId,
                UserFname = user.UserFname,
                UserLname = user.UserLname,
                UserPhoneNumber = user.UserPhoneNumber,
                UserEmail = user.UserEmail
            };

            return View("~/Views/Dashboard/Profile.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileVM vm)
        {
            ModelState.Remove("Password");
            ModelState.Remove("ConfirmPassword");

            if (!string.IsNullOrEmpty(vm.Password))
            {
                if (vm.Password.Length < 6)
                {
                    ModelState.AddModelError("Password", "كلمة المرور يجب أن تكون على الأقل 6 أحرف");
                }

                if (vm.Password != vm.ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "كلمة المرور وتأكيدها غير متطابقين");
                }
            }
            else if (!string.IsNullOrEmpty(vm.ConfirmPassword))
            {
                ModelState.AddModelError("Password", "يجب إدخال كلمة المرور أولاً");
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var user = await _context.Users.FindAsync(vm.UserId);
            if (user == null)
            {
                await HttpContext.SignOutAsync();
                return RedirectToAction("Login", "Auth");
            }

            if (await _context.Users.AnyAsync(u => u.UserEmail == vm.UserEmail && u.UserId != vm.UserId))
            {
                ModelState.AddModelError("UserEmail", "البريد الإلكتروني مستخدم بالفعل");
                return View(vm);
            }

            user.UserFname = vm.UserFname;
            user.UserLname = vm.UserLname;
            user.UserPhoneNumber = vm.UserPhoneNumber;
            user.UserEmail = vm.UserEmail;

            if (!string.IsNullOrEmpty(vm.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(vm.Password);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم تحديث الملف الشخصي بنجاح";
                return RedirectToAction("Profile");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "حدث خطأ أثناء تحديث الملف الشخصي");
                return View("~/Views/Dashboard/Profile.cshtml", vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Calendar()
        {
            var activities = await _context.Activities
                .Select(a => new CalendarEventVM
                {
                    Title = a.ActivityName,
                    Start = a.ActivityDate.HasValue ?
                        new DateTime(a.ActivityDate.Value.Year, a.ActivityDate.Value.Month, a.ActivityDate.Value.Day) :
                        DateTime.MinValue
                })
                .ToListAsync();

            var announcements = await _context.Announcements
                .Select(a => new CalendarEventVM
                {
                    Title = a.AnnTitle,
                    Start = a.AnnDatePosted.HasValue ?
                        new DateTime(a.AnnDatePosted.Value.Year, a.AnnDatePosted.Value.Month, a.AnnDatePosted.Value.Day) :
                        DateTime.MinValue
                })
                .ToListAsync();

            var vm = new CalendarVM
            {
                Events = activities.Concat(announcements).ToList()
            };

            return View("~/Views/Dashboard/Calendar.cshtml", vm);
        }

        [HttpGet]
        [Authorize(Roles = "admin,HeadOfStudentServices,DeputyDean")] // Only certain roles can access reports
        public async Task<IActionResult> Report()
        {
            var totalActivities = await _context.Activities.CountAsync();
            var completedActivities = await _context.Activities
                .CountAsync(a => a.Evaluations.Any());
            var completionRate = totalActivities > 0 ?
                (int)Math.Round((completedActivities / (double)totalActivities) * 100) : 0;

            var vm = new ReportVM
            {
                TotalActivities = totalActivities,
                CompletedActivities = completedActivities,
                CompletionRate = completionRate,

                TopClubs = await _context.Clubs
                    .Select(c => new TopClubVM
                    {
                        ClubName = c.ClubName,
                        AverageScore = (double?)_context.Evaluations
                            .Where(e => _context.Activities
                                .Where(a => a.PlanId == e.PlanId)
                                .Any(a => _context.AnnualOperationalPlans
                                    .Where(p => p.PlanId == a.PlanId)
                                    .Any(p => p.ClubId == c.ClubId)))
                            .Average(e => (decimal?)e.EvaluationScore) ?? 0.0
                    })
                    .OrderByDescending(c => c.AverageScore)
                    .Take(5)
                    .ToListAsync(),

                ActivityTypes = await _context.Activities
                    .GroupBy(a => a.ActivityType)
                    .Select(g => new ActivityTypeCountVM
                    {
                        ActivityType = g.Key,
                        Count = g.Count()
                    })
                    .ToListAsync(),

                MonthlyStats = await _context.Activities
                    .Where(a => a.ActivityDate.HasValue)
                    .GroupBy(a => new {
                        Year = a.ActivityDate.Value.Year,
                        Month = a.ActivityDate.Value.Month
                    })
                    .OrderBy(g => g.Key.Year)
                    .ThenBy(g => g.Key.Month)
                    .Select(g => new MonthlyStatVM
                    {
                        Month = $"{g.Key.Year}-{g.Key.Month:D2}",
                        Count = g.Count()
                    })
                    .ToListAsync()
            };

            return View("~/Views/Dashboard/Report.cshtml", vm);
        }
    }
}