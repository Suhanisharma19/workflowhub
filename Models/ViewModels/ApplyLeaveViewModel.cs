using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models.ViewModels
{
    public class ApplyLeaveViewModel
    {
        [Required]
        [Display(Name = "From Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        
        [Required]
        [Display(Name = "To Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        
        [Required]
        [Display(Name = "Reason")]
        public string Reason { get; set; } = string.Empty;
    }
}