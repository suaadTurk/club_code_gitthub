// Controllers/Admin/ClubController.cs
using Club_App.ApplicationDbContext;
using Club_App.Models;
using Club_App.ViewModels.AdminVMs;
using Club_App.ViewModels.ClubVMs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Club_App.Controllers.Admin
{
    public class ClubController : Controller
    {
        private readonly ClubDbContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private const string ImageUploadFolder = "uploads/clubs";

        public ClubController(ClubDbContext context, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }

        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var clubs = await _context.Clubs
                .Select(c => new ClubViewModel
                {
                    ClubId = c.ClubId,
                    ClubName = c.ClubName,
                    ClubDescription = c.ClubDescription,
                    ClubType = c.ClubType,
                    ClubImage = c.ClubImage
                })
                .ToListAsync();

            return View("~/Views/Dashboard/Club/Index.cshtml", clubs);
        }

        // GET: Admin/Club/Create
        [HttpGet("Create")]
        public IActionResult Create()
        {
            var model = new ClubViewModel();
            PopulateClubTypes(model);
            return View("~/Views/Dashboard/Club/Create.cshtml", model);
        }

        // POST: Admin/Club/Create
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClubViewModel model)
        {
            // Remove validation for fields that shouldn't be validated
            ModelState.Remove("ClubTypes");
            ModelState.Remove("ClubImage");
            ModelState.Remove("ClubImageFile");

            // Also remove any validation errors that might have been added by model binding
            foreach (var key in ModelState.Keys.ToList())
            {
                if (key.Contains("ClubImage") || key.Contains("ClubTypes"))
                {
                    ModelState.Remove(key);
                }
            }

            if (!ModelState.IsValid)
            {
                // Debug: Log model state errors
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new { Field = x.Key, Errors = x.Value.Errors.Select(e => e.ErrorMessage) })
                    .ToList();

                TempData["Error"] = $"Validation failed: The {string.Join(", The ", errors.Select(e => e.Field))} field is required.";
                PopulateClubTypes(model);
                return View("~/Views/Dashboard/Club/Create.cshtml", model);
            }

            try
            {
                var club = new Club
                {
                    ClubName = model.ClubName,
                    ClubDescription = model.ClubDescription,
                    ClubType = model.ClubType
                };

                if (model.ClubImageFile != null && model.ClubImageFile.Length > 0)
                {
                    club.ClubImage = await UploadImage(model.ClubImageFile);
                }

                _context.Add(club);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم إضافة النادي بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating club: {ex.Message}";
                PopulateClubTypes(model);
                return View("~/Views/Dashboard/Club/Create.cshtml", model);
            }
        }

        // GET: Admin/Club/Edit/5
        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var club = await _context.Clubs.FindAsync(id);
            if (club == null)
            {
                return NotFound();
            }

            var model = new ClubViewModel
            {
                ClubId = club.ClubId,
                ClubName = club.ClubName,
                ClubDescription = club.ClubDescription,
                ClubType = club.ClubType,
                ClubImage = club.ClubImage
            };

            PopulateClubTypes(model, club.ClubType);
            return View("~/Views/Dashboard/Club/Edit.cshtml", model);
        }

        // POST: Admin/Club/Edit/5
        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClubViewModel model)
        {
            if (id != model.ClubId)
            {
                return NotFound();
            }

            // Remove validation for fields that shouldn't be validated
            ModelState.Remove("ClubTypes");
            ModelState.Remove("ClubImage");
            ModelState.Remove("ClubImageFile");

            // Also remove any validation errors that might have been added by model binding
            foreach (var key in ModelState.Keys.ToList())
            {
                if (key.Contains("ClubImage") || key.Contains("ClubTypes"))
                {
                    ModelState.Remove(key);
                }
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new { Field = x.Key, Errors = x.Value.Errors.Select(e => e.ErrorMessage) })
                    .ToList();

                TempData["Error"] = $"Validation failed: The {string.Join(", The ", errors.Select(e => e.Field))} field is required.";
                PopulateClubTypes(model, model.ClubType);
                return View("~/Views/Dashboard/Club/Edit.cshtml", model);
            }

            try
            {
                var club = await _context.Clubs.FindAsync(id);
                if (club == null)
                {
                    return NotFound();
                }

                club.ClubName = model.ClubName;
                club.ClubDescription = model.ClubDescription;
                club.ClubType = model.ClubType;

                if (model.ClubImageFile != null && model.ClubImageFile.Length > 0)
                {
                    // Delete old image if exists
                    if (!string.IsNullOrEmpty(club.ClubImage))
                    {
                        DeleteImage(club.ClubImage);
                    }
                    club.ClubImage = await UploadImage(model.ClubImageFile);
                }

                _context.Update(club);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم تحديث بيانات النادي بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClubExists(model.ClubId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating club: {ex.Message}";
                PopulateClubTypes(model, model.ClubType);
                return View("~/Views/Dashboard/Club/Edit.cshtml", model);
            }
        }

        // POST: Admin/Club/Delete/5
        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var club = await _context.Clubs.FindAsync(id);
            if (club == null)
            {
                return NotFound();
            }

            // Delete associated image file
            if (!string.IsNullOrEmpty(club.ClubImage))
            {
                DeleteImage(club.ClubImage);
            }

            _context.Clubs.Remove(club);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم حذف النادي بنجاح";
            return RedirectToAction(nameof(Index));
        }

        private bool ClubExists(int id)
        {
            return _context.Clubs.Any(e => e.ClubId == id);
        }

        private void PopulateClubTypes(ClubViewModel model, string selectedValue = null)
        {
            var clubTypesList = new[]
            {
                new { Value = "Academic", Text = "أكاديمي" },
                new { Value = "Sports", Text = "رياضي" },
                new { Value = "Cultural", Text = "ثقافي" },
                new { Value = "Other", Text = "أخرى" }
            };

            model.ClubTypes = new SelectList(clubTypesList, "Value", "Text", selectedValue);
        }

        private async Task<string> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return null;
            }

            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                throw new ArgumentException("Invalid file type. Only JPG, JPEG, PNG, and GIF files are allowed.");
            }

            var uploadsPath = Path.Combine(_hostingEnvironment.WebRootPath, ImageUploadFolder);
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
            var filePath = Path.Combine(uploadsPath, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return $"/{ImageUploadFolder}/{uniqueFileName}";
        }

        private void DeleteImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
            {
                return;
            }

            var fullPath = Path.Combine(_hostingEnvironment.WebRootPath, imagePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }

        //Added
        [HttpGet("Show/{id}")]
        public async Task<IActionResult> Show(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var club = await _context.Clubs
                .Include(c => c.Users)
                .Include(c => c.AnnualOperationalPlans)
                    .ThenInclude(p => p.Activities)
                .Include(c => c.Achievements)
                .Include(c => c.Evaluations)
                .Include(c => c.StudentPaidWorkRequests)
                .FirstOrDefaultAsync(m => m.ClubId == id);

            if (club == null)
            {
                return NotFound();
            }

            // Calculate average evaluation score
            var averageScore = club.Evaluations != null && club.Evaluations.Any() ?
    (double)club.Evaluations.Average(e => e.EvaluationScore ?? 0m) : 0.0;

            ViewBag.AverageScore = Math.Round(averageScore, 2);
            ViewBag.ClubLevel = GetClubLevel(averageScore);

            return View("~/Views/Dashboard/Club/Show.cshtml", club);
        }

        [HttpGet("Activities/{id}")]
        public async Task<IActionResult> Activities(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var club = await _context.Clubs
                .Include(c => c.AnnualOperationalPlans)
                    .ThenInclude(p => p.Activities)
                .FirstOrDefaultAsync(m => m.ClubId == id);

            if (club == null)
            {
                return NotFound();
            }

            // Separate activities into operational and external
            var operationalActivities = club.AnnualOperationalPlans
                .SelectMany(p => p.Activities)
                .ToList();

            // For this example, we'll treat all activities as operational
            // In a real app, you might have a way to distinguish them
            ViewBag.OperationalActivities = operationalActivities;
            ViewBag.ExternalActivities = new List<Activity>(); // Empty for now

            return View("~/Views/Dashboard/Club/Activities.cshtml", club);
        }

        private string GetClubLevel(double score)
        {
            if (score >= 400) return "الألماسي";
            if (score >= 300) return "الذهـبي";
            if (score >= 200) return "الفضـي";
            return "البـرونزي";
        }
    }
}