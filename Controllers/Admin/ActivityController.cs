using Club_App.ApplicationDbContext;
using Club_App.Models;
using Club_App.ViewModels.ActivityVMS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Club_App.Controllers.Admin
{
    [Authorize]
    [Route("Admin/[controller]/[action]")]  // Changed route template
    public class ActivityController : Controller
    {
        private readonly ClubDbContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public ActivityController(ClubDbContext context, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }

        // GET: Admin/Activity/Index
        [HttpGet]
        public async Task<IActionResult> Index(ActivityIndexViewModel viewModel)
        {
            var query = _context.Activities
                .Include(a => a.Plan)
                .ThenInclude(p => p.Club)
                .AsQueryable();

            if (viewModel.SelectedPlanId.HasValue)
            {
                query = query.Where(a => a.PlanId == viewModel.SelectedPlanId);
            }

            if (viewModel.SelectedClubId.HasValue)
            {
                query = query.Where(a => a.Plan.ClubId == viewModel.SelectedClubId);
            }

            viewModel.Activities = await query.ToListAsync();
            viewModel.Plans = await _context.AnnualOperationalPlans.ToListAsync();
            viewModel.Clubs = await _context.Clubs.ToListAsync();

            return View("~/Views/Dashboard/Activity/Index.cshtml",viewModel);
        }

        // GET: Admin/Activity/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var plans = await _context.AnnualOperationalPlans.ToListAsync();
            if (!plans.Any())
            {
                TempData["ErrorMessage"] = "لا توجد خطط تشغيلية متاحة. يرجى إضافة خطة أولاً";
                return RedirectToAction("Index", "AnnualOperationalPlans");
            }

            return View("~/Views/Dashboard/Activity/Create.cshtml", new ActivityFormViewModel
            {
                Plans = plans,
                ActivityDate = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ActivityFormViewModel viewModel)
        {
            try
            {
                // Always populate Plans first
                viewModel.Plans = await _context.AnnualOperationalPlans.ToListAsync();

                // For CREATE operations, explicitly remove ExistingImagePath from validation
                if (viewModel.ActivityId == 0) // Creating new activity
                {
                    ModelState.Remove("ExistingImagePath");
                    viewModel.ExistingImagePath = null; // Ensure it's null for new activities
                }

                // Validate PlanId
                if (viewModel.PlanId <= 0)
                {
                    ModelState.AddModelError("PlanId", "يجب اختيار خطة تشغيلية صالحة");
                }

                // Process file upload
                string imagePath = null;
                if (viewModel.ActivityImage != null)
                {
                    imagePath = await ProcessUploadedFile(viewModel.ActivityImage);
                    if (imagePath == null)
                    {
                        ModelState.AddModelError("ActivityImage", "فشل في تحميل الصورة");
                    }
                }

                // Debug: Log validation state
                if (!ModelState.IsValid)
                {
                    // Add debugging to see what's invalid
                    foreach (var state in ModelState)
                    {
                        if (state.Value.Errors.Count > 0)
                        {
                            foreach (var error in state.Value.Errors)
                            {
                                Console.WriteLine($"Validation Error - Field: {state.Key}, Error: {error.ErrorMessage}");
                            }
                        }
                    }
                    return View("~/Views/Dashboard/Activity/Create.cshtml", viewModel);
                }

                var activity = new Activity
                {
                    ActivityName = viewModel.ActivityName,
                    ActivityDescription = viewModel.ActivityDescription,
                    TargetGroup = viewModel.TargetGroup,
                    ActivityDate = DateOnly.FromDateTime(viewModel.ActivityDate),
                    ActivityType = viewModel.ActivityType,
                    ExcutorOrigin = viewModel.ExcutorOrigin,
                    ActivityRequestStatus = "pending",
                    ExcutionStatus = "not_started",
                    PlanId = viewModel.PlanId,
                    ActivityImage = imagePath
                };

                _context.Add(activity);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "تم إضافة النشاط بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"حدث خطأ: {ex.Message}";
                if (viewModel.Plans == null)
                {
                    viewModel.Plans = await _context.AnnualOperationalPlans.ToListAsync();
                }
                return View("~/Views/Dashboard/Activity/Create.cshtml", viewModel);
            }
        }


        // GET: Admin/Activity/Edit/5
        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var activity = await _context.Activities
                .Include(a => a.Plan)
                .FirstOrDefaultAsync(a => a.ActivityId == id);

            if (activity == null)
            {
                return NotFound();
            }

            var viewModel = new ActivityFormViewModel
            {
                ActivityId = activity.ActivityId,
                ActivityName = activity.ActivityName,
                ActivityDescription = activity.ActivityDescription,
                TargetGroup = activity.TargetGroup,
                ActivityDate = activity.ActivityDate?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today,
                ActivityType = activity.ActivityType,
                ExcutorOrigin = activity.ExcutorOrigin,
                ActivityRequestStatus = activity.ActivityRequestStatus,
                ExcutionStatus = activity.ExcutionStatus,
                PlanId = activity.PlanId ?? 0,
                ExistingImagePath = activity.ActivityImage,
                Plans = await _context.AnnualOperationalPlans.ToListAsync()
            };

            return View("~/Views/Dashboard/Activity/Edit.cshtml", viewModel);
        }

        // POST: Admin/Activity/Edit/5
        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ActivityFormViewModel viewModel)
        {
            try
            {
                if (id != viewModel.ActivityId)
                {
                    return NotFound();
                }

                // Always populate Plans first
                viewModel.Plans = await _context.AnnualOperationalPlans.ToListAsync();

                // Remove ActivityImage validation errors if it's an edit and existing image exists
                if (viewModel.ActivityId > 0 && viewModel.ActivityImage == null && !string.IsNullOrEmpty(viewModel.ExistingImagePath))
                {
                    ModelState.Remove("ActivityImage");
                }

                // Custom validation: require image for new activities or if no existing image
                if (viewModel.ActivityId == 0 && viewModel.ActivityImage == null)
                {
                    ModelState.AddModelError("ActivityImage", "صورة النشاط مطلوبة للأنشطة الجديدة");
                }
                else if (viewModel.ActivityId > 0 && viewModel.ActivityImage == null && string.IsNullOrEmpty(viewModel.ExistingImagePath))
                {
                    ModelState.AddModelError("ActivityImage", "صورة النشاط مطلوبة");
                }

                if (!ModelState.IsValid)
                {
                    return View("~/Views/Dashboard/Activity/Edit.cshtml", viewModel);
                }

                var activity = await _context.Activities.FindAsync(id);
                if (activity == null)
                {
                    return NotFound();
                }

                // Update properties
                activity.ActivityName = viewModel.ActivityName;
                activity.ActivityDescription = viewModel.ActivityDescription;
                activity.TargetGroup = viewModel.TargetGroup;
                activity.ActivityDate = DateOnly.FromDateTime(viewModel.ActivityDate);
                activity.ActivityType = viewModel.ActivityType;
                activity.ExcutorOrigin = viewModel.ExcutorOrigin;
                activity.ActivityRequestStatus = viewModel.ActivityRequestStatus;
                activity.ExcutionStatus = viewModel.ExcutionStatus;
                activity.PlanId = viewModel.PlanId;

                // Handle image update
                if (viewModel.ActivityImage != null)
                {
                    if (!string.IsNullOrEmpty(activity.ActivityImage))
                    {
                        DeleteFile(activity.ActivityImage);
                    }
                    activity.ActivityImage = await ProcessUploadedFile(viewModel.ActivityImage);
                }

                _context.Update(activity);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "تم تحديث النشاط بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "حدث خطأ أثناء محاولة تحديث النشاط";
                viewModel.Plans = await _context.AnnualOperationalPlans.ToListAsync();
                return View("~/Views/Dashboard/Activity/Edit.cshtml", viewModel);
            }
        }

        private async Task<string> ProcessUploadedFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return null;
            }

            try
            {
                var uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return $"/uploads/{uniqueFileName}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"File upload error: {ex.Message}");
                return null;
            }
        }   


        // POST: Admin/Activity/Delete/5
        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var activity = await _context.Activities.FindAsync(id);
                if (activity == null)
                {
                    TempData["ErrorMessage"] = "النشاط غير موجود";
                    return RedirectToAction(nameof(Index));
                }

                if (!string.IsNullOrEmpty(activity.ActivityImage))
                {
                    DeleteFile(activity.ActivityImage);
                }

                _context.Activities.Remove(activity);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "تم حذف النشاط بنجاح";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "حدث خطأ أثناء محاولة حذف النشاط";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Activity/SavePostInfo/5
        [HttpPost("SavePostInfo/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SavePostInfo(int id, PostActivityInfoViewModel viewModel)
        {
            if (id != viewModel.ActivityId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Index));
            }

            var activity = await _context.Activities.FindAsync(id);
            if (activity == null)
            {
                return NotFound();
            }

            var postInfo = await _context.PostActivityInfos.FirstOrDefaultAsync(p => p.ActivityId == id);

            if (postInfo != null)
            {
                postInfo.PostActDescription = viewModel.PostActDescription;
                postInfo.NumberOfAttendees = viewModel.NumberOfAttendees;

                if (viewModel.PostActImages != null)
                {
                    if (!string.IsNullOrEmpty(postInfo.PostActImages))
                    {
                        DeleteFile(postInfo.PostActImages);
                    }
                    postInfo.PostActImages = await UploadFile(viewModel.PostActImages);
                }

                _context.Update(postInfo);
            }
            else
            {
                postInfo = new PostActivityInfo
                {
                    ActivityId = id,
                    PostActDescription = viewModel.PostActDescription,
                    NumberOfAttendees = viewModel.NumberOfAttendees
                };

                if (viewModel.PostActImages != null)
                {
                    postInfo.PostActImages = await UploadFile(viewModel.PostActImages);
                }

                _context.Add(postInfo);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "تم حفظ معلومات ما بعد التنفيذ بنجاح";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Activity/SaveEvaluation/5
        [HttpPost("SaveEvaluation/{id}")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "DeputyDean,HeadOfStudentServices")]
        public async Task<IActionResult> SaveEvaluation(int id, EvaluationViewModel viewModel)
        {
            if (id != viewModel.ActivityId)
            {
                return NotFound();
            }

            var activity = await _context.Activities
                .Include(a => a.Plan)
                .FirstOrDefaultAsync(a => a.ActivityId == id);

            if (activity == null)
            {
                return NotFound();
            }

            // Validate activity type exists
            var activityType = ActivityTypes.GetActivityType(activity.ActivityType);
            if (activityType == null)
            {
                ModelState.AddModelError("", "نوع النشاط غير معروف");
                return RedirectToAction(nameof(Index));
            }

            // Validate score matches allowed values
            if (!activityType.Degrees.Contains(viewModel.EvaluationScore))
            {
                ModelState.AddModelError("EvaluationScore", "درجة التقييم غير مسموح بها لهذا النوع من الأنشطة");
                return RedirectToAction(nameof(Index));
            }

            // Validate level matches allowed classes
            if (!activityType.Classes.Contains(viewModel.EvaluationLevel))
            {
                ModelState.AddModelError("EvaluationLevel", "فئة التقييم غير مسموح بها لهذا النوع من الأنشطة");
                return RedirectToAction(nameof(Index));
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var evaluation = await _context.Evaluations
                .FirstOrDefaultAsync(e => e.ActivityId == id);

            if (evaluation != null)
            {
                evaluation.EvaluationDate = DateOnly.FromDateTime(viewModel.EvaluationDate);
                evaluation.EvaluationScore = viewModel.EvaluationScore;
                evaluation.EvaluationLevel = viewModel.EvaluationLevel;
                _context.Update(evaluation);
            }
            else
            {
                evaluation = new Evaluation
                {
                    ActivityId = id,
                    PlanId = activity.PlanId,
                    UserId = userId,
                    EvaluationDate = DateOnly.FromDateTime(viewModel.EvaluationDate),
                    EvaluationScore = viewModel.EvaluationScore,
                    EvaluationLevel = viewModel.EvaluationLevel
                };
                _context.Add(evaluation);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "تم حفظ التقييم بنجاح";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"حدث خطأ أثناء حفظ التقييم: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
        private bool ActivityExists(int id)
        {
            return _context.Activities.Any(e => e.ActivityId == id);
        }

        private async Task<string> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return null;
            }

            var uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return "/uploads/" + uniqueFileName;
        }

        private void DeleteFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return;
            }

            var fullPath = Path.Combine(_hostingEnvironment.WebRootPath, filePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }

        //Added endpoints
        [HttpGet]
        public async Task<IActionResult> Feedback(int clubId)
        {
            var viewModel = new ActivityIndexViewModel
            {
                Activities = await _context.Activities
                    .Include(a => a.Plan)
                    .ThenInclude(p => p.Club)
                    .Include(a => a.PostActivityInfos)
                    .Include(a => a.Evaluations)
                    .Where(a => a.Plan.ClubId == clubId)
                    .ToListAsync(),
                Clubs = await _context.Clubs.ToListAsync(),
                Plans = await _context.AnnualOperationalPlans.ToListAsync(),
                SelectedClubId = clubId
            };

            return View("~/Views/Dashboard/Activity/Index.cshtml", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> ClubReview(int clubId, string year)
        {
            var viewModel = new ActivityIndexViewModel
            {
                Activities = await _context.Activities
                    .Include(a => a.Plan)
                    .ThenInclude(p => p.Club)
                    .Include(a => a.PostActivityInfos)
                    .Where(a => a.Plan.ClubId == clubId &&
                               a.Plan.AcademicYear == year &&
                               a.ActivityRequestStatus == "pending")
                    .ToListAsync(),
                Clubs = await _context.Clubs.ToListAsync(),
                Plans = await _context.AnnualOperationalPlans.ToListAsync(),
                SelectedClubId = clubId
            };

            return View("~/Views/Dashboard/Activity/ClubReview.cshtml", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> PlanStatus(string status = "pending")
        {
            var viewModel = new ActivityIndexViewModel
            {
                Clubs = await _context.Clubs
                    .Include(c => c.AnnualOperationalPlans)
                        .ThenInclude(p => p.Activities)
                            .ThenInclude(a => a.PostActivityInfos)
                    .Where(c => c.AnnualOperationalPlans.Any(p =>
                        p.Activities.Any(a => a.ActivityRequestStatus == status)))
                    .ToListAsync(),
                Plans = await _context.AnnualOperationalPlans.ToListAsync()
            };

            ViewBag.Status = status;
            return View("~/Views/Dashboard/Activity/PlanStatus.cshtml", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "DeputyDean,HeadOfStudentServices")]
        public async Task<IActionResult> Review(int id, string status, string reviewNote)
        {
            var activity = await _context.Activities.FindAsync(id);
            if (activity == null)
            {
                return NotFound();
            }

            if (status != "approved" && status != "rejected")
            {
                ModelState.AddModelError("", "حالة المراجعة غير صالحة");
                return RedirectToAction(nameof(ClubReview), new { clubId = activity.Plan?.ClubId });
            }

            activity.ActivityRequestStatus = status;
            activity.ReviewNote = reviewNote;

            try
            {
                _context.Update(activity);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = status == "approved"
                    ? "تمت الموافقة على النشاط بنجاح"
                    : "تم رفض النشاط بنجاح";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"حدث خطأ أثناء حفظ المراجعة: {ex.Message}";
            }

            return RedirectToAction(nameof(ClubReview), new
            {
                clubId = activity.Plan?.ClubId,
                year = activity.Plan?.AcademicYear
            });
        }

    }
}