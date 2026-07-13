using LpgBookingApi.DTOs.Auth;

namespace LpgBookingApi.Services
{
    public interface IAuthService
    {
        Task<AuthResultDto> RegisterAsync(RegisterDto model);
        Task<AuthResultDto> LoginAsync(LoginDto model);
        Task<ForgotPasswordResultDto> ForgotPasswordAsync(ForgotPasswordDto model);
        Task<bool> VerifyOtpAsync(VerifyOtpDto model);
        Task<ResetPasswordResultDto> ResetPasswordAsync(ResetPasswordDto model);
    }
}
