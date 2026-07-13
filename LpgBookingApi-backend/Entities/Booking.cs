using System.Text.Json.Serialization;

namespace LpgBookingApi.Entities
{
    public static class BookingStatuses
    {
        public const string PendingPayment = "PendingPayment";
        public const string Paid = "Paid";
        public const string Assigned = "Assigned";
        public const string OutForDelivery = "OutForDelivery";
        public const string Delivered = "Delivered";
        public const string Cancelled = "Cancelled";
        public const string DeliveryFailed = "DeliveryFailed";
    }

    public class Booking
    {
        public int Id { get; set; }
        
        public int CustomerId { get; set; }
        public CustomerProfile? Customer { get; set; }
        
        public int DistributorId { get; set; }
        public Distributor? Distributor { get; set; }
        
        public int? DeliveryAgentId { get; set; }
        public DeliveryAgent? DeliveryAgent { get; set; }
        
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;
        public DateTime? DeliveryDate { get; set; }
        
        public string Status { get; set; } = BookingStatuses.PendingPayment;
        public int CylinderCount { get; set; } = 1;
        public decimal TotalAmount { get; set; }
        
        public string RazorpayOrderId { get; set; } = string.Empty;
        public string? DeliveryOtp { get; set; }

        [JsonIgnore]
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
