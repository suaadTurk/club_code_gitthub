using BCrypt.Net;
using Club_App.ApplicationDbContext;
using Club_App.Models;
using Club_App.ViewModels.UserVMs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Club_App.Controllers.Admin
{
    [Authorize(Roles = "admin")]
    [Route("Admin/User")]
    public class UserController : Controller
    {
        private readonly ClubDbContext _context;

        public UserController(ClubDbContext context)
        {
            _context = context;
        }

        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .Include(u => u.UserRole)
                .Include(u => u.Club)
                .Where(u => u.UserRole != null && u.UserRole.UserRole1 != "admin")
                .Select(u => new UserViewModel
                {
                    UserId = u.UserId,
                    UserFname = u.UserFname ?? "N/A",
                    UserLname = u.UserLname ?? "N/A",
                    UserEmail = u.UserEmail ?? "N/A",
                    UserPhoneNumber = u.UserPhoneNumber ?? "N/A",
                    ClubName = u.Club != null ? u.Club.ClubName ?? "N/A" : "N/A",
                    RoleName = u.UserRole != null ? u.UserRole.UserRole1 ?? "N/A" : "N/A"
                })
                .ToListAsync();

            return View("~/Views/Dashboard/User/Index.cshtml", users);
        }

        // GET: Admin/User/Create
        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            ViewData["ClubId"] = new SelectList(await _context.Clubs.ToListAsync(), "ClubId", "ClubName");
            ViewData["UserRoleId"] = new SelectList(await _context.UserRoles.ToListAsync(), "UserRoleId", "UserRole1");
            return View("~/Views/Dashboard/User/Create.cshtml");
        }

        // POST: Admin/User/Create
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserFname,UserLname,UserEmail,UserPhoneNumber,UserRoleId,ClubId,Password,ConfirmPassword")] UserCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (await _context.Users.AnyAsync(u => u.UserEmail == model.UserEmail))
                {
                    ModelState.AddModelError("UserEmail", "Email is already in use");
                    ViewData["ClubId"] = new SelectList(await _context.Clubs.ToListAsync(), "ClubId", "ClubName", model.ClubId);
                    ViewData["UserRoleId"] = new SelectList(await _context.UserRoles.ToListAsync(), "UserRoleId", "UserRole1", model.UserRoleId);
                    return View("~/Views/Dashboard/User/Create.cshtml", model);
                }

                var user = new User
                {
                    UserFname = model.UserFname,
                    UserLname = model.UserLname,
                    UserEmail = model.UserEmail,
                    UserPhoneNumber = model.UserPhoneNumber,
                    UserRoleId = model.UserRoleId,
                    ClubId = model.ClubId,
                    Password = BCrypt.Net.BCrypt.HashPassword(model.Password)
                };

                _context.Add(user);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "تم إضافة المستخدم بنجاح";
                return RedirectToAction(nameof(Index));
            }

            ViewData["ClubId"] = new SelectList(await _context.Clubs.ToListAsync(), "ClubId", "ClubName", model.ClubId);
            ViewData["UserRoleId"] = new SelectList(await _context.UserRoles.ToListAsync(), "UserRoleId", "UserRole1", model.UserRoleId);
            return View("~/Views/Dashboard/User/Create.cshtml", model);
        }

        // GET: Admin/User/Edit/5
        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new UserEditViewModel
            {
                UserId = user.UserId,
                UserFname = user.UserFname,
                UserLname = user.UserLname,
                UserEmail = user.UserEmail,
                UserPhoneNumber = user.UserPhoneNumber,
                UserRoleId = user.UserRoleId ?? 0,
                ClubId = user.ClubId
            };

            ViewData["ClubId"] = new SelectList(await _context.Clubs.ToListAsync(), "ClubId", "ClubName", user.ClubId);
            ViewData["UserRoleId"] = new SelectList(await _context.UserRoles.ToListAsync(), "UserRoleId", "UserRole1", user.UserRoleId);
            return View("~/Views/Dashboard/User/Edit.cshtml", model);
        }

        // POST: Admin/User/Edit/5
        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UserId,UserFname,UserLname,UserEmail,UserPhoneNumber,UserRoleId,ClubId,Password,ConfirmPassword")] UserEditViewModel model)
        {
            if (id != model.UserId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return NotFound();
                }

                if (await _context.Users.AnyAsync(u => u.UserEmail == model.UserEmail && u.UserId != id))
                {
                    ModelState.AddModelError("UserEmail", "Email is already in use");
                    ViewData["ClubId"] = new SelectList(await _context.Clubs.ToListAsync(), "ClubId", "ClubName", model.ClubId);
                    ViewData["UserRoleId"] = new SelectList(await _context.UserRoles.ToListAsync(), "UserRoleId", "UserRole1", model.UserRoleId);
                    return View("~/Views/Dashboard/User/Edit.cshtml", model);
                }

                user.UserFname = model.UserFname;
                user.UserLname = model.UserLname;
                user.UserEmail = model.UserEmail;
                user.UserPhoneNumber = model.UserPhoneNumber;
                user.UserRoleId = model.UserRoleId;
                user.ClubId = model.ClubId;

                if (!string.IsNullOrEmpty(model.Password))
                {
                    user.Password = BCrypt.Net.BCrypt.HashPassword(model.Password);
                }

                try
                {
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "تم تحديث بيانات المستخدم بنجاح";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.UserId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["ClubId"] = new SelectList(await _context.Clubs.ToListAsync(), "ClubId", "ClubName", model.ClubId);
            ViewData["UserRoleId"] = new SelectList(await _context.UserRoles.ToListAsync(), "UserRoleId", "UserRole1", model.UserRoleId);
            return View("~/Views/Dashboard/User/Edit.cshtml", model);
        }

        // POST: Admin/User/Delete/5
        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.UserRole)
                    .Include(u => u.Club)
                    .FirstOrDefaultAsync(u => u.UserId == id);

                if (user == null)
                {
                    TempData["ErrorMessage"] = "المستخدم غير موجود";
                    return RedirectToAction(nameof(Index));
                }

                // Store user info for success message
                string userName = $"{user.UserFname} {user.UserLname}";

                // Check if user has any related data that would prevent deletion
                // Add your business logic here if needed
                // For example, check if user has bookings, payments, etc.

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"تم حذف المستخدم '{userName}' بنجاح";
            }
            catch (Exception ex)
            {
                // Log the exception
                TempData["ErrorMessage"] = "حدث خطأ أثناء حذف المستخدم. يرجى المحاولة مرة أخرى.";

                // You can log the actual exception here
                // _logger.LogError(ex, "Error deleting user with ID {UserId}", id);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }
    }
}