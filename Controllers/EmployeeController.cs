using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Data;
using MyMvcApp.Models;
using System.Security.Claims;

namespace MyMvcApp.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Employee> _userManager;

        public EmployeeController(ApplicationDbContext context, UserManager<Employee> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Employee/Profile
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var employee = await _context.Users.FirstOrDefaultAsync(e => e.Id == userId);
            
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // GET: Employee/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Get employee's recent attendance
            var recentAttendance = await _context.Attendances
                .Where(a => a.EmployeeId == userId)
                .OrderByDescending(a => a.Date)
                .Take(5)
                .ToListAsync();

            // Get employee's recent leave requests
            var recentLeaves = await _context.LeaveRequests
                .Where(l => l.EmployeeId == userId)
                .OrderByDescending(l => l.AppliedDate)
                .Take(5)
                .ToListAsync();

            // Pass data to view using ViewBag
            ViewBag.RecentAttendance = recentAttendance;
            ViewBag.RecentLeaves = recentLeaves;

            return View();
        }

        // GET: Employee/EditProfile
        public async Task<IActionResult> EditProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var employee = await _context.Users.FirstOrDefaultAsync(e => e.Id == userId);
            
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST: Employee/EditProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(Employee model)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var employee = await _context.Users.FirstOrDefaultAsync(e => e.Id == userId);
                
                if (employee == null)
                {
                    return NotFound();
                }

                // Update employee details
                employee.FirstName = model.FirstName;
                employee.LastName = model.LastName;
                employee.Department = model.Department;

                _context.Users.Update(employee);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Profile updated successfully.";
                return RedirectToAction(nameof(Profile));
            }

            return View(model);
        }
    }
}