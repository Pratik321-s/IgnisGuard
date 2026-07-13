using System.ComponentModel.DataAnnotations;

namespace LpgBookingApi.DTOs.Distributor
{
    public class CompleteDistributorProfileDto
    {
        [Required]
        public string AgencyName { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string ContactNumber { get; set; } = string.Empty;

        [Required]
        [Range(10, 10000)]
        public int InventoryCapacity { get; set; }

        [Required]
        [Range(0, 10000)]
        public int CurrentStock { get; set; }
    }
}
