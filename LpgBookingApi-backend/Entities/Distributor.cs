using System.Text.Json.Serialization;

namespace LpgBookingApi.Entities
{
    public class Distributor
    {
        public int Id { get; set; }
        
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
        
        public string AgencyName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public int InventoryCapacity { get; set; }
        public int CurrentStock { get; set; }

        [JsonIgnore]
        public ICollection<DeliveryAgent> DeliveryAgents { get; set; } = new List<DeliveryAgent>();

        [JsonIgnore]
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
