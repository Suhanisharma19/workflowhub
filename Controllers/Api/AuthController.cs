using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;
using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly SignInManager<Employee> _signInManager;
        private readonly UserManager<Employee> _userManager;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            SignInManager<Employee> signInManager,
            UserManager<Employee> userManager,
            ILogger<AuthController> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                {
                    return BadRequest(new { success = false, message = "Email and password are required." });
                }

                // Attempt to sign in
                var result = await _signInManager.PasswordSignInAsync(
                    request.Email, 
                    request.Password, 
                    request.RememberMe, 
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User logged in via API.");
                    
                    // Get user to determine redirect URL
                    var user = await _userManager.FindByEmailAsync(request.Email);
                    var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
                    
                    return Ok(new { 
                        success = true, 
                        message = "Login successful!",
                        redirectUrl = isAdmin ? "/Admin/Dashboard" : "/Employee/Dashboard"
                    });
                }
                
                if (result.IsLockedOut)
                {
                    return BadRequest(new { success = false, message = "User account is locked out." });
                }
                
                if (result.IsNotAllowed)
                {
                    return BadRequest(new { success = false, message = "Login not allowed. Please confirm your email." });
                }
                
                return BadRequest(new { success = false, message = "Invalid email or password." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during API login attempt.");
                return StatusCode(500, new { success = false, message = "An error occurred during login." });
            }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");
            return Ok(new { success = true, message = "Logout successful!" });
        }
    }

    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}