using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Data;
using MyMvcApp.Models;
using MyMvcApp.Models.ViewModels;
using System.Security.Claims;

namespace MyMvcApp.Controllers
{
    [Authorize]
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Employee> _userManager;

        public AttendanceController(ApplicationDbContext context, UserManager<Employee> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Attendance
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var attendances = await _context.Attendances
                .Where(a => a.EmployeeId == userId)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            var viewModel = attendances.Select(a => new AttendanceViewModel
            {
                Id = a.Id,
                EmployeeId = a.EmployeeId ?? string.Empty,
                Date = a.Date,
                Status = a.Status ?? string.Empty
            }).ToList();

            return View(viewModel);
        }

        // GET: Attendance/Mark
        public IActionResult Mark()
        {
            return View();
        }

        // POST: Attendance/Mark
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Mark(DateTime date)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            
            // Check if attendance already exists for today
            var existingAttendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.EmployeeId == userId && a.Date.Date == date.Date);

            if (existingAttendance != null)
            {
                TempData["ErrorMessage"] = "Attendance already marked for this date.";
                return RedirectToAction(nameof(Index));
            }

            var attendance = new Attendance
            {
                EmployeeId = userId,
                Date = date.Date,
                Status = "Present"
            };

            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Attendance marked successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Attendance/History
        public async Task<IActionResult> History()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var attendances = await _context.Attendances
                .Where(a => a.EmployeeId == userId)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            var viewModel = attendances.Select(a => new AttendanceViewModel
            {
                Id = a.Id,
                EmployeeId = a.EmployeeId ?? string.Empty,
                Date = a.Date,
                Status = a.Status ?? string.Empty
            }).ToList();

            return View(viewModel);
        }

        // Admin: View today's attendance
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> TodaysAttendance()
        {
            var today = DateTime.Today;
            var attendances = await _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.Date.Date == today)
                .ToListAsync();

            var viewModel = attendances.Select(a => new AttendanceViewModel
            {
                Id = a.Id,
                EmployeeId = a.EmployeeId ?? string.Empty,
                Date = a.Date,
                Status = a.Status ?? string.Empty,
                EmployeeName = a.Employee != null ? $"{a.Employee.FirstName} {a.Employee.LastName}" : string.Empty
            }).ToList();

            return View(viewModel);
        }

        // Admin: Edit attendance
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance == null)
            {
                return NotFound();
            }

            var viewModel = new AttendanceViewModel
            {
                Id = attendance.Id,
                EmployeeId = attendance.EmployeeId ?? string.Empty,
                Date = attendance.Date,
                Status = attendance.Status ?? string.Empty
            };

            return View(viewModel);
        }

        // POST: Attendance/Edit
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AttendanceViewModel viewModel)
        {
            // Check if the date is in the past (more than 1 day ago)
            if (viewModel.Date < DateTime.Today.AddDays(-1))
            {
                ModelState.AddModelError("Date", "Cannot edit attendance records for dates more than 1 day in the past.");
                return View(viewModel);
            }

            if (ModelState.IsValid)
            {
                var attendance = await _context.Attendances.FindAsync(viewModel.Id);
                if (attendance == null)
                {
                    return NotFound();
                }

                attendance.Date = viewModel.Date;
                attendance.Status = viewModel.Status;

                _context.Attendances.Update(attendance);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Attendance updated successfully.";
                return RedirectToAction(nameof(TodaysAttendance));
            }

            return View(viewModel);
        }
    }
}