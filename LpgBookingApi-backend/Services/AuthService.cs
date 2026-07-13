using LpgBookingApi.DTOs.Auth;
using LpgBookingApi.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LpgBookingApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            IEmailService emailService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _emailService = emailService;
        }

        public async Task<AuthResultDto> RegisterAsync(RegisterDto model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
            {
                return new AuthResultDto
                {
                    IsSuccess = false,
                    Errors = new[] { "User already exists with this email address." }
                };
            }

            var user = new ApplicationUser
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.Email,
                Role = model.Role,
                IsActive = true,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                return new AuthResultDto
                {
                    IsSuccess = false,
                    Errors = createResult.Errors.Select(e => e.Description)
                };
            }

         
            if (!await _roleManager.RoleExistsAsync(model.Role))
            {
                await _roleManager.CreateAsync(new IdentityRole(model.Role));
            }
            await _userManager.AddToRoleAsync(user, model.Role);

          
            var token = await GenerateJwtTokenAsync(user);

            return new AuthResultDto
            {
                IsSuccess = true,
                Token = token,
                Email = user.Email ?? string.Empty,
                Role = user.Role,
                UserId = user.Id
            };
        }

        public async Task<AuthResultDto> LoginAsync(LoginDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return new AuthResultDto
                {
                    IsSuccess = false,
                    Errors = new[] { "Invalid email or password." }
                };
            }

            if (!user.IsActive)
            {
                return new AuthResultDto
                {
                    IsSuccess = false,
                    Errors = new[] { "Your account has been deactivated. Please contact support." }
                };
            }

            var passwordValid = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!passwordValid)
            {
                return new AuthResultDto
                {
                    IsSuccess = false,
                    Errors = new[] { "Invalid email or password." }
                };
            }

            var token = await GenerateJwtTokenAsync(user);

            return new AuthResultDto
            {
                IsSuccess = true,
                Token = token,
                Email = user.Email ?? string.Empty,
                Role = user.Role,
                UserId = user.Id
            };
        }

        public async Task<ForgotPasswordResultDto> ForgotPasswordAsync(ForgotPasswordDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return new ForgotPasswordResultDto
                {
                    IsSuccess = false,
                    Errors = new[] { "User with this email address does not exist." }
                };
            }

            await _userManager.UpdateSecurityStampAsync(user);
            var otp = await _userManager.GenerateUserTokenAsync(user, "Email", "ResetPassword");

            var subject = "LPG Cylinder Booking - Password Reset OTP";
            var body = $@"
                <div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px; max-width: 600px; margin: 0 auto; background-color: #ffffff;'>
                    <h2 style='color: #ff5e36; text-align: center;'>Password Reset Request</h2>
                    <p>Hello,</p>
                    <p>We received a request to reset your password for your LPG Cylinder Booking account.</p>
                    <div style='text-align: center; margin: 30px 0;'>
                        <p style='font-size: 14px; color: #64748b; margin-bottom: 5px;'>Your 6-Digit One-Time Password (OTP)</p>
                        <h1 style='font-size: 36px; letter-spacing: 5px; color: #0f172a; margin: 0; padding: 10px 20px; background-color: #f1f5f9; display: inline-block; border-radius: 6px;'>{otp}</h1>
                    </div>
                    <p style='color: #64748b; font-size: 13px;'>This OTP is valid for 15 minutes. If you did not request a password reset, please ignore this email.</p>
                    <hr style='border: none; border-top: 1px solid #e2e8f0; margin: 20px 0;' />
                    <p style='color: #94a3b8; font-size: 11px; text-align: center;'>LPG Booking & Distribution Management System &copy; 2026</p>
                </div>";

            try
            {
                await _emailService.SendEmailAsync(model.Email, subject, body);
            }
            catch (Exception ex)
            {
                return new ForgotPasswordResultDto
                {
                    IsSuccess = false,
                    Errors = new[] { $"Failed to send OTP email: {ex.Message}" }
                };
            }

            return new ForgotPasswordResultDto
            {
                IsSuccess = true,
                Token = string.Empty, 
                Message = "An OTP code has been dispatched to your email address."
            };
        }

        public async Task<bool> VerifyOtpAsync(VerifyOtpDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return false;
            }

            return await _userManager.VerifyUserTokenAsync(user, "Email", "ResetPassword", model.Otp);
        }

        public async Task<ResetPasswordResultDto> ResetPasswordAsync(ResetPasswordDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return new ResetPasswordResultDto
                {
                    IsSuccess = false,
                    Errors = new[] { "User with this email address does not exist." }
                };
            }

            var isOtpValid = await _userManager.VerifyUserTokenAsync(user, "Email", "ResetPassword", model.Otp);
            if (!isOtpValid)
            {
                return new ResetPasswordResultDto
                {
                    IsSuccess = false,
                    Errors = new[] { "The OTP entered is invalid or has expired." }
                };
            }

            var removeResult = await _userManager.RemovePasswordAsync(user);
            if (!removeResult.Succeeded)
            {
                return new ResetPasswordResultDto
                {
                    IsSuccess = false,
                    Errors = removeResult.Errors.Select(e => e.Description)
                };
            }

            var addResult = await _userManager.AddPasswordAsync(user, model.NewPassword);
            if (!addResult.Succeeded)
            {
                return new ResetPasswordResultDto
                {
                    IsSuccess = false,
                    Errors = addResult.Errors.Select(e => e.Description)
                };
            }

            return new ResetPasswordResultDto
            {
                IsSuccess = true,
                Message = "Password reset successfully."
            };
        }

        private async Task<string> GenerateJwtTokenAsync(ApplicationUser user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["Key"] ?? throw new InvalidOperationException("JWT Secret Key is not configured.");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var userRoles = await _userManager.GetRolesAsync(user);

            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("role", user.Role) 
            };

            foreach (var role in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(authClaims),
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryMinutes"] ?? "60")),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
