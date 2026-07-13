using System.Text.Json.Serialization;

namespace LpgBookingApi.Entities
{
    public class DeliveryAgent
    {
        public int Id { get; set; }
        
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
        
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string VehicleNumber { get; set; } = string.Empty;
        
        public int DistributorId { get; set; }
        public Distributor? Distributor { get; set; }
        
        public bool IsAvailable { get; set; } = true;

        [JsonIgnore]
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
