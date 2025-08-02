using Club_App.ApplicationDbContext;
using Club_App.Models;
using Club_App.ViewModels;
using Club_App.ViewModels.AnnualOperationalPlanVMs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Club_App.Controllers.Admin
{
    [Authorize(Roles = "admin")]
    [Route("Admin/AnnualOperationalPlan")]
    public class AnnualOperationalPlanController : Controller
    {
        private readonly ClubDbContext _context;

        public AnnualOperationalPlanController(ClubDbContext context)
        {
            _context = context;
        }

        // GET: Admin/AnnualOperationalPlan
        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var plans = await _context.AnnualOperationalPlans
                .Include(p => p.Club)
                .Select(p => new AnnualOperationalPlanViewModel
                {
                    PlanId = p.PlanId,
                    AcademicYear = p.AcademicYear,
                    DateSubmitted = p.DateSubmitted ?? DateOnly.FromDateTime(DateTime.Today),
                    ClubId = p.ClubId,
                    ClubName = p.Club != null ? p.Club.ClubName : string.Empty
                })
                .ToListAsync();

            return View("~/Views/Dashboard/AnnualOperationalPlan/Index.cshtml", plans);
        }

        // GET: Admin/AnnualOperationalPlan/Create
        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            var clubs = await _context.Clubs.ToListAsync();

            var model = new AnnualOperationalPlanViewModel
            {
                DateSubmitted = DateOnly.FromDateTime(DateTime.Today),
                Clubs = clubs
            };

            return View("~/Views/Dashboard/AnnualOperationalPlan/Create.cshtml", model);
        }

        // POST: Admin/AnnualOperationalPlan/Create
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AnnualOperationalPlanViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (!model.ClubId.HasValue)
                {
                    ModelState.AddModelError("ClubId", "Club is required");
                    model.Clubs = await _context.Clubs.ToListAsync();
                    return View(model);
                }

                var plan = new AnnualOperationalPlan
                {
                    AcademicYear = model.AcademicYear,
                    DateSubmitted = model.DateSubmitted,
                    ClubId = model.ClubId.Value
                };

                _context.Add(plan);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "تم إضافة الخطة بنجاح";
                return RedirectToAction(nameof(Index));
            }

            model.Clubs = await _context.Clubs.ToListAsync();
            return View("~/Views/Dashboard/AnnualOperationalPlan/Create.cshtml", model);
        }

        // GET: Admin/AnnualOperationalPlan/Edit/5
        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var plan = await _context.AnnualOperationalPlans.FindAsync(id);
            if (plan == null)
            {
                return NotFound();
            }

            var model = new AnnualOperationalPlanViewModel
            {
                PlanId = plan.PlanId,
                AcademicYear = plan.AcademicYear,
                DateSubmitted = plan.DateSubmitted ?? DateOnly.FromDateTime(DateTime.Today),
                ClubId = plan.ClubId,
                Clubs = await _context.Clubs.ToListAsync()
            };

            return View("~/Views/Dashboard/AnnualOperationalPlan/Edit.cshtml", model);
        }

        // POST: Admin/AnnualOperationalPlan/Edit/5
        [HttpPost("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AnnualOperationalPlanViewModel model)
        {
            if (id != model.PlanId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var plan = await _context.AnnualOperationalPlans.FindAsync(id);
                    if (plan == null)
                    {
                        return NotFound();
                    }

                    if (!model.ClubId.HasValue)
                    {
                        ModelState.AddModelError("ClubId", "Club is required");
                        model.Clubs = await _context.Clubs.ToListAsync();
                        return View(model);
                    }

                    plan.AcademicYear = model.AcademicYear;
                    plan.DateSubmitted = model.DateSubmitted;
                    plan.ClubId = model.ClubId.Value;

                    _context.Update(plan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PlanExists(model.PlanId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                TempData["SuccessMessage"] = "تم تحديث الخطة بنجاح";
                return RedirectToAction(nameof(Index));
            }

            model.Clubs = await _context.Clubs.ToListAsync();
            return View("~/Views/Dashboard/AnnualOperationalPlan/Edit.cshtml", model);
        }

        // POST: Admin/AnnualOperationalPlan/Delete/5 - ONLY THIS DELETE METHOD SHOULD EXIST
        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var plan = await _context.AnnualOperationalPlans.FindAsync(id);
            if (plan != null)
            {
                _context.AnnualOperationalPlans.Remove(plan);
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "تم حذف الخطة بنجاح";
            return RedirectToAction(nameof(Index));
        }

        private bool PlanExists(int id)
        {
            return _context.AnnualOperationalPlans.Any(e => e.PlanId == id);
        }
    }
}