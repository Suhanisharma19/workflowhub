using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models.ViewModels
{
    public class LeaveViewModel
    {
        public int Id { get; set; }
        
        [Display(Name = "Employee ID")]
        public string EmployeeId { get; set; } = string.Empty;
        
        [Display(Name = "From Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        
        [Display(Name = "To Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        
        [Display(Name = "Reason")]
        public string Reason { get; set; } = string.Empty;
        
        [Display(Name = "Status")]
        public string Status { get; set; } = string.Empty;
        
        [Display(Name = "Applied Date")]
        [DataType(DataType.Date)]
        public DateTime AppliedDate { get; set; }
        
        [Display(Name = "Duration (Days)")]
        public int Duration { get; set; }
        
        [Display(Name = "Employee Name")]
        public string EmployeeName { get; set; } = string.Empty;
    }
}