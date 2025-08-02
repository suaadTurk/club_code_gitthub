using Club_App.ApplicationDbContext;
using Club_App.Models;
using Club_App.ViewModels.AnnouncementVMs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Club_App.Controllers.Admin
{
    [Authorize(Roles = "admin")]
    [Route("Admin/[controller]/[action]")]
    public class AnnouncementController : Controller
    {
        private readonly ClubDbContext _context;

        public AnnouncementController(ClubDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var announcements = await _context.Announcements
                .Include(a => a.User)
                .OrderByDescending(a => a.AnnDatePosted)
                .Select(a => new AnnouncementViewModel
                {
                    AnnId = a.AnnId,
                    AnnTitle = a.AnnTitle,
                    AnnDescription = a.AnnDescription,
                    AnnDatePosted = a.AnnDatePosted ?? DateOnly.MinValue,
                    UserName = $"{a.User.UserFname} {a.User.UserLname}"
                })
                .ToListAsync();

            return View("~/Views/Dashboard/Announcement/Index.cshtml", announcements);
        }

        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View("~/Views/Dashboard/Announcement/Create.cshtml",
                new AnnouncementViewModel { AnnDatePosted = DateOnly.FromDateTime(DateTime.Today) });
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AnnouncementViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                var announcement = new Announcement
                {
                    AnnTitle = model.AnnTitle,
                    AnnDescription = model.AnnDescription,
                    AnnDatePosted = model.AnnDatePosted,
                    UserId = userId
                };

                _context.Add(announcement);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "تمت إضافة الإعلان بنجاح";
                return RedirectToAction(nameof(Index));
            }
            return View("~/Views/Dashboard/Announcement/Create.cshtml", model);
        }

        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var announcement = await _context.Announcements.FindAsync(id);
            if (announcement == null)
            {
                return NotFound();
            }

            var model = new AnnouncementViewModel
            {
                AnnId = announcement.AnnId,
                AnnTitle = announcement.AnnTitle,
                AnnDescription = announcement.AnnDescription,
                AnnDatePosted = announcement.AnnDatePosted ?? DateOnly.FromDateTime(DateTime.Today)
            };

            return View("~/Views/Dashboard/Announcement/Edit.cshtml", model);
        }

        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AnnouncementViewModel model)
        {
            if (id != model.AnnId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var announcement = await _context.Announcements.FindAsync(id);
                    if (announcement == null)
                    {
                        return NotFound();
                    }

                    announcement.AnnTitle = model.AnnTitle;
                    announcement.AnnDescription = model.AnnDescription;
                    announcement.AnnDatePosted = model.AnnDatePosted;

                    _context.Update(announcement);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AnnouncementExists(model.AnnId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                TempData["SuccessMessage"] = "تم تحديث الإعلان بنجاح";
                return RedirectToAction(nameof(Index));
            }
            return View("~/Views/Dashboard/Announcement/Edit.cshtml", model);
        }

        // Fixed: POST action should match the form action name
        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var announcement = await _context.Announcements.FindAsync(id);
            if (announcement != null)
            {
                _context.Announcements.Remove(announcement);
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "تم حذف الإعلان";
            return RedirectToAction(nameof(Index));
        }

        private bool AnnouncementExists(int id)
        {
            return _context.Announcements.Any(e => e.AnnId == id);
        }
    }
}