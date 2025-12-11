using Microsoft.AspNetCore.Identity;

namespace MyMvcApp.Models
{
    public class Employee : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Department { get; set; }
        public DateTime DateOfJoining { get; set; }
        public bool IsActive { get; set; } = true;
        
        // Computed property for full name
        public string Name 
        { 
            get 
            { 
                return $"{FirstName} {LastName}".Trim(); 
            } 
        }
        
        // Role property (handled by Identity framework)
        public string Role 
        { 
            get 
            { 
                // This will be determined by the roles assigned in the database
                return "Employee"; // Default role
            } 
        }
    }
}