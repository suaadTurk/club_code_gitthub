using Club_App.ApplicationDbContext;
using Club_App.Models;
using Club_App.ViewModels.WebsiteVMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Club_App.Controllers
{
    public class WebsiteController : Controller
    {
        private readonly ClubDbContext _context;

        public WebsiteController(ClubDbContext context)
        {
            _context = context;
        }

        public IActionResult Home()
        {
            var latestActivities = _context.Activities
                .OrderByDescending(a => a.ActivityDate)
                .Take(3)
                .ToList();

            var announcements = _context.Announcements
                .OrderByDescending(a => a.AnnDatePosted)
                .Take(3)
                .ToList();

            var achievements = _context.Achievements
                .Where(a => a.ClubId != null)
                .Join(
                    _context.Clubs,
                    achievement => achievement.ClubId,
                    club => club.ClubId,
                    (achievement, club) => new AchievementWithClub
                    {
                        Achievement = achievement,
                        ClubName = club.ClubName
                    }
                )
                .OrderByDescending(x => x.Achievement.AchievementDate)
                .Take(20)
                .ToList();

            var stats = new
            {
                Activities = _context.Activities.Count(),
                Clubs = _context.Clubs.Count(),
                ClubSupervisors = _context.Users.Count(u => u.UserRoleId == 2),
                Students = _context.Users.Count(u => u.UserRoleId == 3),
                PlanProgress = CalculatePlanProgress(),
                Ach = _context.Achievements.Count() 
            };

            return View(new WebsiteHomeViewModel
            {
                LatestActivities = latestActivities,
                Announcements = announcements,
                Achievements = achievements, 
                Stats = stats
            });
        }

        public IActionResult Clubs(string search)
        {
            var query = _context.Clubs.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(c => c.ClubName.Contains(search));
            }

            var clubs = query.ToList()
                .GroupBy(c => c.ClubType)
                .ToDictionary(g => g.Key, g => g.ToList());

            return View(new ClubsViewModel
            {
                Clubs = clubs,
                Search = search
            });
        }

        public IActionResult Announcements(string search)
        {
            var query = _context.Announcements.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(a =>
                    a.AnnTitle.Contains(search) ||
                    a.AnnDescription.Contains(search));
            }

            var announcements = query
                .OrderByDescending(a => a.AnnDatePosted)
                .ToList();

            return View(new AnnouncementsViewModel
            {
                Announcements = announcements,
                Search = search
            });
        }

        public IActionResult Activities(string search, string filter)
        {
            var query = _context.Activities.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(a =>
                    a.ActivityName.Contains(search) ||
                    a.ActivityDescription.Contains(search));
            }

            var today = DateOnly.FromDateTime(DateTime.Today);

            if (!string.IsNullOrEmpty(filter))
            {
                switch (filter.ToLower())
                {
                    case "upcoming":
                        query = query.Where(a => a.ActivityDate >= today)
                            .OrderBy(a => a.ActivityDate);
                        break;
                    case "past":
                        query = query.Where(a => a.ActivityDate < today)
                            .OrderByDescending(a => a.ActivityDate);
                        break;
                    case "featured":
                        query = query.Where(a => a.ActivityType == "featured")
                            .OrderByDescending(a => a.ActivityDate);
                        break;
                    default:
                        query = query.OrderByDescending(a => a.ActivityDate);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(a => a.ActivityDate);
            }

            var activities = query.ToList();

            return View(new ActivitiesViewModel
            {
                Activities = activities,
                Search = search,
                Filter = filter
            });
        }

        public IActionResult Register()
        {
            return View();
        }

        private string CalculatePlanProgress()
        {
            var totalActivities = _context.Activities.Count();
            var executedActivities = _context.Activities
                .Count(a => a.ExcutionStatus == "completed");

            return totalActivities > 0
                ? $"{Math.Round((double)executedActivities / totalActivities * 100)}%"
                : "0%";
        }
    }
}