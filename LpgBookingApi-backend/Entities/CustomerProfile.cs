using System.Text.Json.Serialization;

namespace LpgBookingApi.Entities
{
    public class CustomerProfile
    {
        public int Id { get; set; }
        
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
        
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PinCode { get; set; } = string.Empty;
        
        public string ConnectionNumber { get; set; } = string.Empty;
        
        public int? PreferredDistributorId { get; set; }
        public Distributor? PreferredDistributor { get; set; }
        
        public string Status { get; set; } = "Active";

        [JsonIgnore]
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
