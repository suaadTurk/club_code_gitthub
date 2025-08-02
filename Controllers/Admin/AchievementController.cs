using Club_App.ApplicationDbContext;
using Club_App.Models;
using Club_App.ViewModels.AchievementVMs;
using Club_App.ViewModels.AdminVMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Club_App.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    public class AchievementController : Controller
    {
        private readonly ClubDbContext _context;

        public AchievementController(ClubDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Achievement
        public async Task<IActionResult> Index()
        {
            var achievements = await _context.Achievements
                .Include(a => a.Activity)
                    .ThenInclude(act => act.Plan)
                        .ThenInclude(p => p.Club)  // Only include Club through Activity->Plan->Club
                .OrderByDescending(a => a.AchievementDate)
                .ToListAsync();

            var viewModel = new AchievementIndexViewModel
            {
                Achievements = achievements
            };

            return View("~/Views/Dashboard/Achievement/Index.cshtml", viewModel);
        }

        // GET: Admin/Achievement/Create
        public async Task<IActionResult> Create(int? clubId)
        {
            var clubs = await _context.Clubs.ToListAsync();
            var activities = new List<Activity>();

            if (clubId.HasValue)
            {
                activities = await GetActivitiesByClubId(clubId.Value);
            }

            var viewModel = new AchievementFormViewModel
            {
                Clubs = clubs,
                Activities = activities,
                AchievementDate = DateOnly.FromDateTime(DateTime.Now)
            };

            return View("~/Views/Dashboard/Achievement/Create.cshtml", viewModel);
        }

        // POST: Admin/Achievement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AchievementFormViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var achievement = new Achievement
                {
                    AchievementDate = viewModel.AchievementDate,
                    AchievementDescription = viewModel.AchievementDescription,
                    Award = viewModel.Award,
                    AchievedBy = viewModel.AchievedBy,
                    AwardLevel = viewModel.AwardLevel,
                    ClubId = viewModel.ClubId,
                    ActivityId = viewModel.ActivityId
                };

                _context.Add(achievement);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "تمت إضافة الإنجاز بنجاح";
                return RedirectToAction(nameof(Index));
            }

            viewModel.Clubs = await _context.Clubs.ToListAsync();
            if (viewModel.ClubId > 0)
            {
                viewModel.Activities = await GetActivitiesByClubId(viewModel.ClubId);
            }
            else
            {
                viewModel.Activities = new List<Activity>();
            }

            return View("~/Views/Dashboard/Achievement/Create.cshtml", viewModel);
        }

        // GET: Admin/Achievement/Edit/5
        public async Task<IActionResult> Edit(int? id, int? clubId)
        {
            if (id == null)
            {
                return NotFound();
            }

            var achievement = await _context.Achievements.FindAsync(id);
            if (achievement == null)
            {
                return NotFound();
            }

            var selectedClubId = clubId ?? achievement.ClubId;
            var activities = await GetActivitiesByClubId(selectedClubId ?? 0);

            var viewModel = new AchievementFormViewModel
            {
                AchievementId = achievement.AchievementId,
                AchievementDate = achievement.AchievementDate ?? DateOnly.FromDateTime(DateTime.Now),
                AchievementDescription = achievement.AchievementDescription,
                Award = achievement.Award,
                AchievedBy = achievement.AchievedBy,
                AwardLevel = achievement.AwardLevel,
                ClubId = achievement.ClubId ?? 0,
                ActivityId = achievement.ActivityId ?? 0,
                Clubs = await _context.Clubs.ToListAsync(),
                Activities = activities
            };

            return View("~/Views/Dashboard/Achievement/Edit.cshtml", viewModel);
        }

        // POST: Admin/Achievement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AchievementFormViewModel viewModel)
        {
            if (id != viewModel.AchievementId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var achievement = await _context.Achievements.FindAsync(id);
                    if (achievement == null)
                    {
                        return NotFound();
                    }

                    achievement.AchievementDate = viewModel.AchievementDate;
                    achievement.AchievementDescription = viewModel.AchievementDescription;
                    achievement.Award = viewModel.Award;
                    achievement.AchievedBy = viewModel.AchievedBy;
                    achievement.AwardLevel = viewModel.AwardLevel;
                    achievement.ClubId = viewModel.ClubId;
                    achievement.ActivityId = viewModel.ActivityId;

                    _context.Update(achievement);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "تم تعديل الإنجاز بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AchievementExists(viewModel.AchievementId))
                    {
                        return NotFound();
                    }
                    throw;
                }
            }

            viewModel.Clubs = await _context.Clubs.ToListAsync();
            if (viewModel.ClubId > 0)
            {
                viewModel.Activities = await GetActivitiesByClubId(viewModel.ClubId);
            }
            else
            {
                viewModel.Activities = new List<Activity>();
            }

            return View("~/Views/Dashboard/Achievement/Edit.cshtml", viewModel);
        }

        // POST: Admin/Achievement/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var achievement = await _context.Achievements.FindAsync(id);
            if (achievement != null)
            {
                _context.Achievements.Remove(achievement);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "تم حذف الإنجاز بنجاح";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool AchievementExists(int id)
        {
            return _context.Achievements.Any(e => e.AchievementId == id);
        }

        private async Task<List<Activity>> GetActivitiesByClubId(int clubId)
        {
            var planIds = await _context.AnnualOperationalPlans
                .Where(p => p.ClubId == clubId)
                .Select(p => p.PlanId)
                .ToListAsync();

            return await _context.Activities
                .Where(a => planIds.Contains(a.PlanId ?? 0))
                .ToListAsync();
        }

        [HttpGet]
        public async Task<IActionResult> GetActivitiesByClub(int clubId)
        {
            var activities = await GetActivitiesByClubId(clubId);
            return Json(activities);
        }
    }
}