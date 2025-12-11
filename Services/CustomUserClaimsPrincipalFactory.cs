using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MyMvcApp.Models;
using System.Security.Claims;

namespace MyMvcApp.Services
{
    public class CustomUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<Employee>
    {
        public CustomUserClaimsPrincipalFactory(
            UserManager<Employee> userManager,
            IOptions<IdentityOptions> optionsAccessor)
            : base(userManager, optionsAccessor)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(Employee user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            
            // Add role claims
            var userManager = UserManager; // Get the UserManager from base class
            if (await userManager.IsInRoleAsync(user, "Admin"))
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, "Admin"));
            }
            else
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, "Employee"));
            }
            
            return identity;
        }
    }
}