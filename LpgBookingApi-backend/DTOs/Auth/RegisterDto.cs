using System.ComponentModel.DataAnnotations;

namespace LpgBookingApi.DTOs.Auth
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        [RegularExpression(@"^[a-zA-Z\s'-]{2,50}$", ErrorMessage = "First name can only contain letters, spaces, hyphens, and apostrophes, and must be at least 2 characters.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
        [RegularExpression(@"^[a-zA-Z\s'-]{2,50}$", ErrorMessage = "Last name can only contain letters, spaces, hyphens, and apostrophes, and must be at least 2 characters.")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Admin|Distributor|DeliveryAgent|Customer)$", ErrorMessage = "Role must be Admin, Distributor, DeliveryAgent, or Customer.")]
        public string Role { get; set; } = "Customer";
    }
}
