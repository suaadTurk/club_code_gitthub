using BCrypt.Net;
using Club_App.ApplicationDbContext;
using Club_App.Models;
using Club_App.ViewModels.AuthVMs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Club_App.Controllers
{
    public class AuthController : Controller
    {
        private readonly ClubDbContext _context;
        private readonly ILogger<AuthController> _logger;

        public AuthController(ClubDbContext context, ILogger<AuthController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if email already exists
                if (await _context.Users.AnyAsync(u => u.UserEmail == model.Email))
                {
                    ModelState.AddModelError("Email", "البريد الإلكتروني مستخدم بالفعل");
                    return View(model);
                }

                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        // Determine role ID based on UserType
                        int roleId = model.UserType == "admin" ? 1 : 2; // Assuming 1 = admin, 2 = user

                        var user = new User
                        {
                            UserFname = model.Username,
                            UserLname = string.Empty,
                            UserEmail = model.Email,
                            Password = BCrypt.Net.BCrypt.HashPassword(model.Password),
                            UserPhoneNumber = model.PhoneNumber,
                            UserRoleId = roleId,
                            ClubId = null
                        };

                        _context.Users.Add(user);
                        await _context.SaveChangesAsync();

                        await transaction.CommitAsync();

                        TempData["Success"] = "تم التسجيل بنجاح! الرجاء تسجيل الدخول.";
                        return RedirectToAction("Login");
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        _logger.LogError(ex, "Error during registration");
                        ModelState.AddModelError(string.Empty, "حدث خطأ أثناء التسجيل. الرجاء المحاولة مرة أخرى.");
                        return View(model);
                    }
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _context.Users
                        .Include(u => u.UserRole)
                        .FirstOrDefaultAsync(u => u.UserEmail == model.Email);

                    _logger.LogInformation($"Login attempt for email: {model.Email}");

                    if (user != null)
                    {
                        _logger.LogInformation($"User found: {user.UserFname}, Role: {user.UserRole?.UserRole1}");

                        if (BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
                        {
                            _logger.LogInformation("Password verified successfully");

                            // Create authentication cookie manually
                            var claims = new List<Claim>
                            {
                                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                                new Claim(ClaimTypes.Email, user.UserEmail),
                                new Claim(ClaimTypes.Name, user.UserFname),
                                new Claim(ClaimTypes.Role, user.UserRole?.UserRole1 ?? "User")
                            };

                            // Add ClubId claim if user has a club assigned (for ClubSupervisor role)
                            if (user.ClubId.HasValue)
                            {
                                claims.Add(new Claim("ClubID", user.ClubId.Value.ToString()));
                            }

                            _logger.LogInformation($"Creating claims for user: {user.UserFname}");
                            foreach (var claim in claims)
                            {
                                _logger.LogInformation($"Claim: {claim.Type} = {claim.Value}");
                            }

                            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                            var principal = new ClaimsPrincipal(identity);

                            var authProperties = new AuthenticationProperties
                            {
                                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60) // Set expiration
                            };

                            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

                            _logger.LogInformation("User signed in successfully");

                            return RedirectToUserDashboard(user);
                        }
                        else
                        {
                            _logger.LogWarning("Password verification failed");
                        }
                    }
                    else
                    {
                        _logger.LogWarning($"User not found for email: {model.Email}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during login process");
                    ModelState.AddModelError(string.Empty, "حدث خطأ أثناء تسجيل الدخول. الرجاء المحاولة مرة أخرى.");
                    return View(model);
                }

                ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Home", "Website");
        }

        private IActionResult RedirectToUserDashboard(User user)
        {
            _logger.LogInformation($"Redirecting user {user.UserFname} with role {user.UserRole?.UserRole1} to dashboard");

            // All users go to the same dashboard, but see different menus based on their roles
            return RedirectToAction("Dashboard", "Admin");
        }
    }
}