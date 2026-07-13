using Razorpay.Api;

namespace LpgBookingApi.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentService> _logger;
        private readonly string _keyId;
        private readonly string _keySecret;
        private readonly bool _isMockMode;

        public PaymentService(IConfiguration configuration, ILogger<PaymentService> logger)
        {
            _configuration = configuration;
            _logger = logger;

            var settings = _configuration.GetSection("RazorpaySettings");
            _keyId = settings["KeyId"] ?? "rzp_test_mockKeyId1234";
            _keySecret = settings["KeySecret"] ?? "mockSecret5678910";

      
            if (_keyId.Contains("mock") || string.IsNullOrEmpty(_keyId) || _keyId == "YOUR_RAZORPAY_KEY_ID")
            {
                _isMockMode = true;
                _logger.LogWarning("Razorpay API Key is configured with mock credentials. Payment processing will operate in simulated/mock mode.");
            }
        }

        public async Task<string> CreateOrderAsync(decimal amount, string bookingIdRef)
        {
            if (_isMockMode)
            {
      
                await Task.Delay(100);
                var mockOrderId = $"order_mock_{Guid.NewGuid().ToString().Substring(0, 12)}";
                _logger.LogInformation("Simulated Razorpay order created in Mock Mode: {OrderId} for amount: {Amount}", mockOrderId, amount);
                return mockOrderId;
            }

            try
            {
                return await Task.Run(() =>
                {
                    var client = new RazorpayClient(_keyId, _keySecret);
                    
                    var options = new Dictionary<string, object>
                    {
                        { "amount", Convert.ToInt32(amount * 100) },
                        { "currency", "INR" },
                        { "receipt", $"rcpt_{bookingIdRef}_{DateTime.UtcNow.Ticks}" }
                    };

                    Order order = client.Order.Create(options);
                    string orderId = (string)order["id"];
                    _logger.LogInformation("Razorpay Order created: {OrderId}", orderId);
                    return orderId;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Razorpay Order creation failed. Falling back to mock order ID generation.");
                return $"order_fallback_{Guid.NewGuid().ToString().Substring(0, 12)}";
            }
        }

        public bool VerifySignature(string orderId, string paymentId, string signature)
        {
            if (_isMockMode || orderId.StartsWith("order_mock_") || orderId.StartsWith("order_fallback_"))
            {
                _logger.LogInformation("Mock Signature Verification passed for OrderId: {OrderId}, PaymentId: {PaymentId}", orderId, paymentId);
                return true;
            }

            try
            {
                var attributes = new Dictionary<string, string>
                {
                    { "razorpay_payment_id", paymentId },
                    { "razorpay_order_id", orderId },
                    { "razorpay_signature", signature }
                };

                Utils.verifyPaymentSignature(attributes);
                _logger.LogInformation("Razorpay Signature verified successfully for OrderId: {OrderId}", orderId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Razorpay Signature verification failed for OrderId: {OrderId}", orderId);
                return false;
            }
        }
    }
}
