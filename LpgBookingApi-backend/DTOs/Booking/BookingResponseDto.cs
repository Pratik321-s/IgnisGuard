namespace LpgBookingApi.DTOs.Booking
{
    public class BookingResponseDto
    {
        public int Id { get; set; }
        public string CustomerEmail { get; set; } = string.Empty;
        public string ConnectionNumber { get; set; } = string.Empty;
        public string DistributorName { get; set; } = string.Empty;
        public int DistributorId { get; set; }
        public string DeliveryAgentName { get; set; } = string.Empty;
        public int? DeliveryAgentId { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int CylinderCount { get; set; }
        public decimal TotalAmount { get; set; }
        public string RazorpayOrderId { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PinCode { get; set; } = string.Empty;
        public string? DeliveryOtp { get; set; }
    }
}
