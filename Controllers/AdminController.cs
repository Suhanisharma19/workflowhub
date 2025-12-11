using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Data;
using MyMvcApp.Models;
using MyMvcApp.Models.ViewModels;

namespace MyMvcApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Employee> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<Employee> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            // Set ViewBag for sidebar
            ViewBag.ShowSidebar = true;
            
            var employees = await _context.Users.CountAsync();
            var pendingLeaves = await _context.LeaveRequests.CountAsync(l => l.Status == "Pending");
            var todayAttendances = await _context.Attendances.CountAsync(a => a.Date.Date == DateTime.Today);
            
            // Get monthly absentee report
            var startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            
            var monthlyAbsenteeReport = await _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.Date >= startDate && a.Date <= endDate && a.Status == "Absent")
                .GroupBy(a => a.EmployeeId)
                .Select(g => new
                {
                    EmployeeId = g.Key,
                    EmployeeName = g.First().Employee != null ? 
                        $"{g.First().Employee.FirstName} {g.First().Employee.LastName}" : "Unknown",
                    AbsentCount = g.Count()
                })
                .OrderByDescending(x => x.AbsentCount)
                .ToListAsync();
            
            // Get recent pending leaves for quick actions
            var recentPendingLeaves = await _context.LeaveRequests
                .Include(l => l.Employee)
                .Where(l => l.Status == "Pending")
                .OrderByDescending(l => l.AppliedDate)
                .Take(5)
                .ToListAsync();
            
            // Get recent attendance records for quick actions
            var recentAttendanceRecords = await _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.Date.Date == DateTime.Today)
                .OrderByDescending(a => a.Date)
                .Take(5)
                .ToListAsync();

            ViewBag.Employees = employees;
            ViewBag.PendingLeaves = pendingLeaves;
            ViewBag.TodayAttendances = todayAttendances;
            ViewBag.MonthlyAbsenteeReport = monthlyAbsenteeReport;
            ViewBag.RecentPendingLeaves = recentPendingLeaves;
            ViewBag.RecentAttendanceRecords = recentAttendanceRecords;

            return View();
        }

        // GET: Admin/Employees
        public async Task<IActionResult> Employees()
        {
            // Set ViewBag for sidebar
            ViewBag.ShowSidebar = true;
            
            var employees = await _context.Users.ToListAsync();
            return View(employees);
        }

        // GET: Admin/AttendanceList
        public async Task<IActionResult> AttendanceList()
        {
            // Set ViewBag for sidebar
            ViewBag.ShowSidebar = true;
            
            var attendances = await _context.Attendances
                .Include(a => a.Employee)
                .OrderByDescending(a => a.Date)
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

        // GET: Admin/LeaveRequests
        public async Task<IActionResult> LeaveRequests()
        {
            // Set ViewBag for sidebar
            ViewBag.ShowSidebar = true;
            
            var leaveRequests = await _context.LeaveRequests
                .Include(l => l.Employee)
                .OrderByDescending(l => l.AppliedDate)
                .ToListAsync();

            var pendingCount = await _context.LeaveRequests.CountAsync(l => l.Status == "Pending");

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

            ViewBag.PendingCount = pendingCount;

            return View(viewModel);
        }

        // GET: Admin/Reports
        public async Task<IActionResult> Reports()
        {
            // Set ViewBag for sidebar
            ViewBag.ShowSidebar = true;
            
            // Get attendance summary
            var attendanceSummary = await _context.Attendances
                .GroupBy(a => a.Date.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Present = g.Count(a => a.Status == "Present"),
                    Absent = g.Count(a => a.Status == "Absent")
                })
                .OrderByDescending(x => x.Date)
                .Take(30)
                .ToListAsync();

            // Get leave summary
            var leaveSummary = await _context.LeaveRequests
                .GroupBy(l => l.Status)
                .Select(g => new
                {
                    Status = g.Key ?? string.Empty,
                    Count = g.Count()
                })
                .ToListAsync();

            ViewBag.AttendanceSummary = attendanceSummary;
            ViewBag.LeaveSummary = leaveSummary;

            return View();
        }
    }
}