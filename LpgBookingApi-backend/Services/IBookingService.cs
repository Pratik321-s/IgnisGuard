using LpgBookingApi.DTOs.Booking;
using LpgBookingApi.DTOs.Payment;

namespace LpgBookingApi.Services
{
    public interface IBookingService
    {
        Task<BookingResponseDto> CreateBookingAsync(string userId, CreateBookingDto model);
        Task<IEnumerable<BookingResponseDto>> GetCustomerBookingsAsync(string userId);
        Task<IEnumerable<BookingResponseDto>> GetDistributorBookingsAsync(string userId);
        Task<IEnumerable<BookingResponseDto>> GetDeliveryAgentBookingsAsync(string userId);
        Task<IEnumerable<BookingResponseDto>> GetAllBookingsAsync();
        Task<BookingResponseDto> AssignDeliveryAgentAsync(int bookingId, int agentId, string distributorUserId);
        Task<BookingResponseDto> UpdateDeliveryStatusAsync(int bookingId, string status, string agentUserId, string? otp = null);
        Task<BookingResponseDto?> GetBookingByIdAsync(int id);
        Task<BookingResponseDto> VerifyPaymentAndConfirmBookingAsync(VerifyPaymentDto model);
        Task<BookingResponseDto> CancelBookingAsync(int bookingId, string userId);
        Task<LpgBookingApi.Entities.DeliveryAgent?> GetDeliveryAgentByUserIdAsync(string userId);
    }
}
