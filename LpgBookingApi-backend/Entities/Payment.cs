namespace LpgBookingApi.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        
        public int BookingId { get; set; }
        public Booking? Booking { get; set; }
        
        public string RazorpayOrderId { get; set; } = string.Empty;
        public string RazorpayPaymentId { get; set; } = string.Empty;
        public string RazorpaySignature { get; set; } = string.Empty;
        
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pending";
    }
}
