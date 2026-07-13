namespace LpgBookingApi.Services
{
    public interface IPaymentService
    {
        Task<string> CreateOrderAsync(decimal amount, string bookingIdRef);
        bool VerifySignature(string orderId, string paymentId, string signature);
    }
}
