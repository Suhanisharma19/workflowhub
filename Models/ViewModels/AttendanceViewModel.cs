using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models.ViewModels
{
    public class AttendanceViewModel
    {
        public int Id { get; set; }
        
        [Display(Name = "Employee ID")]
        public string EmployeeId { get; set; } = string.Empty;
        
        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }
        
        [Display(Name = "Status")]
        public string Status { get; set; } = string.Empty;
        
        [Display(Name = "Employee Name")]
        public string EmployeeName { get; set; } = string.Empty;
    }
}