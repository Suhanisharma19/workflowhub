using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        
        [Required]
        public string EmployeeId { get; set; } = string.Empty;
        
        [Required]
        public DateTime Date { get; set; }
        
        // Simplified status to match specification
        public string Status { get; set; } = string.Empty; // Present / Absent
        
        // Navigation property
        public virtual Employee? Employee { get; set; }
    }
}