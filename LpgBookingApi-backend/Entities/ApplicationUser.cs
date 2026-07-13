using Microsoft.AspNetCore.Identity;

namespace LpgBookingApi.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; 
        public bool IsActive { get; set; } = true;
    }
}
