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
    public class LeaveController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Employee> _userManager;

        public LeaveController(ApplicationDbContext context, UserManager<Employee> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Leave
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var leaveRequests = await _context.LeaveRequests
                .Where(l => l.EmployeeId == userId)
                .OrderByDescending(l => l.AppliedDate)
                .ToListAsync();

            // Convert to view model
            var viewModel = leaveRequests.Select(l => new LeaveViewModel
            {
                Id = l.Id,
                EmployeeId = l.EmployeeId ?? string.Empty,
                StartDate = l.FromDate,
                EndDate = l.ToDate,
                Reason = l.Reason ?? string.Empty,
                Status = l.Status ?? string.Empty,
                AppliedDate = l.AppliedDate,
                Duration = (l.ToDate - l.FromDate).Days + 1,
                EmployeeName = string.Empty // Will be populated in views if needed
            }).ToList();

            return View(viewModel);
        }

        // GET: Leave/MyRequests
        public async Task<IActionResult> MyRequests()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var leaveRequests = await _context.LeaveRequests
                .Where(l => l.EmployeeId == userId)
                .OrderByDescending(l => l.AppliedDate)
                .ToListAsync();

            // Convert to view model
            var viewModel = leaveRequests.Select(l => new LeaveViewModel
            {
                Id = l.Id,
                EmployeeId = l.EmployeeId ?? string.Empty,
                StartDate = l.FromDate,
                EndDate = l.ToDate,
                Reason = l.Reason ?? string.Empty,
                Status = l.Status ?? string.Empty,
                AppliedDate = l.AppliedDate,
                Duration = (l.ToDate - l.FromDate).Days + 1
            }).ToList();

            return View(viewModel);
        }

        // GET: Leave/Apply
        public IActionResult Apply()
        {
            return View();
        }

        // POST: Leave/Apply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(ApplyLeaveViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if start date is in the past
                if (model.StartDate < DateTime.Today)
                {
                    ModelState.AddModelError("StartDate", "Cannot apply for leave in the past.");
                    return View(model);
                }
                
                // Check if end date is before start date
                if (model.EndDate < model.StartDate)
                {
                    ModelState.AddModelError("EndDate", "End date cannot be before start date.");
                    return View(model);
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                
                // Check for overlapping leave dates
                var overlappingLeave = await _context.LeaveRequests
                    .AnyAsync(l => l.EmployeeId == userId &&
                                   l.Status != "Rejected" &&
                                   ((model.StartDate >= l.FromDate && model.StartDate <= l.ToDate) ||
                                    (model.EndDate >= l.FromDate && model.EndDate <= l.ToDate) ||
                                    (model.StartDate <= l.FromDate && model.EndDate >= l.ToDate)));
                
                if (overlappingLeave)
                {
                    ModelState.AddModelError("", "The selected leave dates overlap with an existing leave request.");
                    return View(model);
                }
                
                var leaveRequest = new LeaveRequest
                {
                    EmployeeId = userId,
                    FromDate = model.StartDate,
                    ToDate = model.EndDate,
                    Reason = model.Reason,
                    Status = "Pending",
                    AppliedDate = DateTime.Now
                };

                _context.LeaveRequests.Add(leaveRequest);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Leave application submitted successfully.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Leave/Status
        public async Task<IActionResult> Status()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var leaveRequests = await _context.LeaveRequests
                .Where(l => l.EmployeeId == userId)
                .OrderByDescending(l => l.AppliedDate)
                .ToListAsync();

            // Convert to view model
            var viewModel = leaveRequests.Select(l => new LeaveViewModel
            {
                Id = l.Id,
                EmployeeId = l.EmployeeId ?? string.Empty,
                StartDate = l.FromDate,
                EndDate = l.ToDate,
                Reason = l.Reason ?? string.Empty,
                Status = l.Status ?? string.Empty,
                AppliedDate = l.AppliedDate,
                Duration = (l.ToDate - l.FromDate).Days + 1
            }).ToList();

            return View(viewModel);
        }

        // Admin: View all leave applications
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AllApplications()
        {
            var leaveRequests = await _context.LeaveRequests
                .Include(l => l.Employee)
                .OrderByDescending(l => l.AppliedDate)
                .ToListAsync();

            // Convert to view model
            var viewModel = leaveRequests.Select(l => new LeaveViewModel
            {
                Id = l.Id,
                EmployeeId = l.EmployeeId ?? string.Empty,
                StartDate = l.FromDate,
                EndDate = l.ToDate,
                Reason = l.Reason ?? string.Empty,
                Status = l.Status ?? string.Empty,
                AppliedDate = l.AppliedDate,
                Duration = (l.ToDate - l.FromDate).Days + 1,
                EmployeeName = l.Employee != null ? $"{l.Employee.FirstName} {l.Employee.LastName}" : string.Empty
            }).ToList();

            return View(viewModel);
        }

        // Admin: View pending leave applications
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PendingLeaves()
        {
            var leaveRequests = await _context.LeaveRequests
                .Include(l => l.Employee)
                .Where(l => l.Status == "Pending")
                .OrderByDescending(l => l.AppliedDate)
                .ToListAsync();

            // Convert to view model
            var viewModel = leaveRequests.Select(l => new LeaveViewModel
            {
                Id = l.Id,
                EmployeeId = l.EmployeeId ?? string.Empty,
                StartDate = l.FromDate,
                EndDate = l.ToDate,
                Reason = l.Reason ?? string.Empty,
                Status = l.Status ?? string.Empty,
                AppliedDate = l.AppliedDate,
                Duration = (l.ToDate - l.FromDate).Days + 1,
                EmployeeName = l.Employee != null ? $"{l.Employee.FirstName} {l.Employee.LastName}" : string.Empty
            }).ToList();

            return View(viewModel);
        }

        // Admin: Approve leave
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            if (leaveRequest == null)
            {
                return NotFound();
            }

            leaveRequest.Status = "Approved";

            _context.LeaveRequests.Update(leaveRequest);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Leave application approved.";
            return RedirectToAction(nameof(AllApplications));
        }

        // Admin: Reject leave
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            if (leaveRequest == null)
            {
                return NotFound();
            }

            leaveRequest.Status = "Rejected";

            _context.LeaveRequests.Update(leaveRequest);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Leave application rejected.";
            return RedirectToAction(nameof(AllApplications));
        }
    }
}