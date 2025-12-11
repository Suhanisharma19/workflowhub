using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models
{
    public class LeaveRequest
    {
        public int Id { get; set; }
        
        [Required]
        public string EmployeeId { get; set; } = string.Empty;
        
        [Required]
        public DateTime FromDate { get; set; }
        
        [Required]
        public DateTime ToDate { get; set; }
        
        public string Reason { get; set; } = string.Empty;
        
        public string Status { get; set; } = "Pending"; // Pending/Approved/Rejected
        
        public DateTime AppliedDate { get; set; } = DateTime.Now;
        
        // Calculated property for leave duration
        public int Duration => (ToDate - FromDate).Days + 1;
        
        // Navigation properties
        public virtual Employee? Employee { get; set; }
    }
}