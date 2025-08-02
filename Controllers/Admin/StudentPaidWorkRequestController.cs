// Controllers/Admin/StudentPaidWorkRequestController.cs
using Club_App.ApplicationDbContext;
using Club_App.Models;
using Club_App.ViewModels.StudentPaidWorkRequestVMs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Club_App.Controllers.Admin
{
    [Route("Admin/[controller]")]
    public class StudentPaidWorkRequestController : Controller
    {
        private readonly ClubDbContext _context;

        public StudentPaidWorkRequestController(ClubDbContext context)
        {
            _context = context;
        }

        // GET: Admin/StudentPaidWorkRequest
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            if (!User.IsInRole("admin"))
                return RedirectToAction("Login", "Auth");

            var requests = await _context.StudentPaidWorkRequests
                .Include(r => r.User)
                .Select(r => new StudentPaidWorkRequestViewModel
                {
                    WorkRequestId = r.WorkRequestId,
                    WorkDescription = r.WorkDescription,
                    WorkPayAmount = r.WorkPayAmount ?? 0m,
                    StudentFname = r.StudentFname,
                    StudentLname = r.StudentLname,
                    StudentId = r.StudentId,
                    Status = r.Status,
                    UserId = r.UserId ?? 0
                })
                .ToListAsync();

            return View("~/Views/Dashboard/StudentPaidWorkRequest/Index.cshtml", requests);
        }

        // GET: Admin/StudentPaidWorkRequest/Create
        [HttpGet("Create")]
        public IActionResult Create()
        {
            if (!User.IsInRole("admin"))
                return RedirectToAction("Login", "Auth");

            return View("~/Views/Dashboard/StudentPaidWorkRequest/Create.cshtml");
        }

        // POST: Admin/StudentPaidWorkRequest/Create
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentPaidWorkRequestViewModel model)
        {
            if (!User.IsInRole("admin"))
                return RedirectToAction("Login", "Auth");

            if (ModelState.IsValid)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var user = await _context.Users.FindAsync(userId);

                if (user == null)
                {
                    await HttpContext.SignOutAsync();
                    return RedirectToAction("Login", "Auth");
                }

                var request = new StudentPaidWorkRequest
                {
                    WorkDescription = model.WorkDescription,
                    WorkPayAmount = model.WorkPayAmount,
                    StudentFname = model.StudentFname,
                    StudentLname = model.StudentLname,
                    StudentId = model.StudentId,
                    Status = model.Status,
                    UserId = user.UserId
                };

                _context.Add(request);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم إضافة الطلب بنجاح";
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Dashboard/StudentPaidWorkRequest/Create.cshtml", model);
        }

        // GET: Admin/StudentPaidWorkRequest/Edit/5
        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!User.IsInRole("admin"))
                return RedirectToAction("Login", "Auth");

            if (id == null)
            {
                return NotFound();
            }

            var request = await _context.StudentPaidWorkRequests.FindAsync(id);
            if (request == null)
            {
                return NotFound();
            }

            var model = new StudentPaidWorkRequestViewModel
            {
                WorkRequestId = request.WorkRequestId,
                WorkDescription = request.WorkDescription,
                WorkPayAmount = request.WorkPayAmount ?? 0m,
                StudentFname = request.StudentFname,
                StudentLname = request.StudentLname,
                StudentId = request.StudentId,
                Status = request.Status,
                UserId = request.UserId ?? 0
            };

            return View("~/Views/Dashboard/StudentPaidWorkRequest/Edit.cshtml", model);
        }

        // POST: Admin/StudentPaidWorkRequest/Edit/5
        [HttpPost("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StudentPaidWorkRequestViewModel model)
        {
            if (!User.IsInRole("admin"))
                return RedirectToAction("Login", "Auth");

            if (id != model.WorkRequestId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var request = await _context.StudentPaidWorkRequests.FindAsync(id);
                    if (request == null)
                    {
                        return NotFound();
                    }

                    request.WorkDescription = model.WorkDescription;
                    request.WorkPayAmount = model.WorkPayAmount;
                    request.StudentFname = model.StudentFname;
                    request.StudentLname = model.StudentLname;
                    request.StudentId = model.StudentId;
                    request.Status = model.Status;

                    _context.Update(request);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "تم تعديل الطلب بنجاح";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RequestExists(model.WorkRequestId))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View("~/Views/Dashboard/StudentPaidWorkRequest/Edit.cshtml", model);
        }

        // POST: Admin/StudentPaidWorkRequest/Delete/5
        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!User.IsInRole("admin"))
                return RedirectToAction("Login", "Auth");

            try
            {
                var request = await _context.StudentPaidWorkRequests.FindAsync(id);
                if (request == null)
                {
                    TempData["Error"] = "الطلب غير موجود أو تم حذفه مسبقاً";
                    return RedirectToAction(nameof(Index));
                }
                var studentName = $"{request.StudentFname} {request.StudentLname}";

                _context.StudentPaidWorkRequests.Remove(request);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"تم حذف طلب التشغيل للطالب {studentName} بنجاح";
            }
            catch (DbUpdateException ex)
            {
                TempData["Error"] = "حدث خطأ أثناء حذف الطلب. قد يكون مرتبطاً ببيانات أخرى";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "حدث خطأ غير متوقع أثناء حذف الطلب";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool RequestExists(int id)
        {
            return _context.StudentPaidWorkRequests.Any(e => e.WorkRequestId == id);
        }
    }
}