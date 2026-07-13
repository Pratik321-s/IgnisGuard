namespace LpgBookingApi.DTOs.Customer
{
    public class CustomerResponseDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PinCode { get; set; } = string.Empty;
        public string ConnectionNumber { get; set; } = string.Empty;
        public int? PreferredDistributorId { get; set; }
        public string PreferredDistributorName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
