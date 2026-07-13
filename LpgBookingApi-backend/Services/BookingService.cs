using LpgBookingApi.DTOs.Booking;
using LpgBookingApi.DTOs.Payment;
using LpgBookingApi.Entities;
using LpgBookingApi.Repositories;
using Microsoft.AspNetCore.Identity;

namespace LpgBookingApi.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IRepository<Distributor> _distributorRepository;
        private readonly IRepository<DeliveryAgent> _deliveryAgentRepository;
        private readonly IRepository<Payment> _paymentRepository;
        private readonly IPaymentService _paymentService;
        private readonly UserManager<ApplicationUser> _userManager;

        private const decimal CylinderUnitPrice = 950.00m;

        public BookingService(
            IBookingRepository bookingRepository,
            ICustomerRepository customerRepository,
            IRepository<Distributor> distributorRepository,
            IRepository<DeliveryAgent> deliveryAgentRepository,
            IRepository<Payment> paymentRepository,
            IPaymentService paymentService,
            UserManager<ApplicationUser> userManager)
        {
            _bookingRepository = bookingRepository;
            _customerRepository = customerRepository;
            _distributorRepository = distributorRepository;
            _deliveryAgentRepository = deliveryAgentRepository;
            _paymentRepository = paymentRepository;
            _paymentService = paymentService;
            _userManager = userManager;
        }

        public async Task<BookingResponseDto> CreateBookingAsync(string userId, CreateBookingDto model)
        {
            var customer = await _customerRepository.GetProfileWithDetailsAsync(userId);
            if (customer == null)
            {
                throw new InvalidOperationException("Please complete your profile details before booking a cylinder.");
            }

            if (customer.Status == "Suspended")
            {
                throw new InvalidOperationException("Your gas connection has been suspended. Please contact the administrator.");
            }

            if (!customer.PreferredDistributorId.HasValue)
            {
                throw new InvalidOperationException("Please choose a preferred distributor in your profile first.");
            }

            if (model.CylinderCount != 1)
            {
                throw new InvalidOperationException("You can only order exactly 1 cylinder per booking.");
            }

            var lastBookings = await _bookingRepository.GetCustomerBookingsAsync(customer.Id);
            var lastBooking = lastBookings.FirstOrDefault(b => b.Status != BookingStatuses.Cancelled);
            if (lastBooking != null)
            {
                var daysSinceLastBooking = (DateTime.UtcNow - lastBooking.BookingDate).TotalDays;
                if (daysSinceLastBooking < 25)
                {
                    var remainingDays = Math.Ceiling(25 - daysSinceLastBooking);
                    throw new InvalidOperationException($"Minimum gap between refills is 25 days. You can book another cylinder in {remainingDays} day(s).");
                }
            }

            var totalAmount = model.CylinderCount * CylinderUnitPrice;

            var razorpayOrderId = await _paymentService.CreateOrderAsync(totalAmount, "booking_order");

            var booking = new Booking
            {
                CustomerId = customer.Id,
                DistributorId = customer.PreferredDistributorId.Value,
                BookingDate = DateTime.UtcNow,
                Status = BookingStatuses.PendingPayment,
                CylinderCount = model.CylinderCount,
                TotalAmount = totalAmount,
                RazorpayOrderId = razorpayOrderId
            };

            await _bookingRepository.AddAsync(booking);
            await _bookingRepository.SaveChangesAsync();

            var savedBooking = await _bookingRepository.GetBookingWithDetailsAsync(booking.Id);
            return MapToDto(savedBooking!);
        }

        public async Task<IEnumerable<BookingResponseDto>> GetCustomerBookingsAsync(string userId)
        {
            var customers = await _customerRepository.FindAsync(c => c.UserId == userId);
            var customer = customers.FirstOrDefault();
            if (customer == null)
            {
                return Enumerable.Empty<BookingResponseDto>();
            }

            var list = await _bookingRepository.GetCustomerBookingsAsync(customer.Id);
            return list.Select(MapToDto);
        }

        public async Task<IEnumerable<BookingResponseDto>> GetDistributorBookingsAsync(string userId)
        {
            var distributors = await _distributorRepository.FindAsync(d => d.UserId == userId);
            var distributor = distributors.FirstOrDefault();
            if (distributor == null)
            {
                return Enumerable.Empty<BookingResponseDto>();
            }

            var list = await _bookingRepository.GetDistributorBookingsAsync(distributor.Id);
            return list.Select(MapToDto);
        }

        public async Task<IEnumerable<BookingResponseDto>> GetDeliveryAgentBookingsAsync(string userId)
        {
            var agents = await _deliveryAgentRepository.FindAsync(da => da.UserId == userId);
            var agent = agents.FirstOrDefault();
            if (agent == null)
            {
                return Enumerable.Empty<BookingResponseDto>();
            }

            var list = await _bookingRepository.GetDeliveryAgentBookingsAsync(agent.Id);
            return list.Select(MapToDto);
        }

        public async Task<IEnumerable<BookingResponseDto>> GetAllBookingsAsync()
        {
            var list = await _bookingRepository.GetAllAsync();
            

            var detailedList = new List<BookingResponseDto>();
            foreach (var b in list)
            {
                var detailed = await _bookingRepository.GetBookingWithDetailsAsync(b.Id);
                if (detailed != null)
                {
                    detailedList.Add(MapToDto(detailed));
                }
            }
            return detailedList;
        }

        public async Task<BookingResponseDto> AssignDeliveryAgentAsync(int bookingId, int agentId, string distributorUserId)
        {
            var distributors = await _distributorRepository.FindAsync(d => d.UserId == distributorUserId);
            var distributor = distributors.FirstOrDefault();
            if (distributor == null)
            {
                throw new InvalidOperationException("Distributor profile not found.");
            }

            var booking = await _bookingRepository.GetBookingWithDetailsAsync(bookingId);
            if (booking == null)
            {
                throw new KeyNotFoundException("Booking not found.");
            }

            if (booking.DistributorId != distributor.Id)
            {
                throw new InvalidOperationException("You are not authorized to manage this booking.");
            }

            if (booking.Status != BookingStatuses.Paid)
            {
                throw new InvalidOperationException("Only paid bookings can be assigned to delivery agents.");
            }

            var agent = await _deliveryAgentRepository.GetByIdAsync(agentId);
            if (agent == null || agent.DistributorId != distributor.Id)
            {
                throw new KeyNotFoundException("Selected delivery agent does not exist under your distribution.");
            }

            if (!agent.IsAvailable)
            {
                throw new InvalidOperationException("Selected delivery agent is currently marked as unavailable.");
            }

            if (distributor.CurrentStock < booking.CylinderCount)
            {
                throw new InvalidOperationException($"Insufficient cylinder inventory. Current Stock: {distributor.CurrentStock}. Requested: {booking.CylinderCount}");
            }

            distributor.CurrentStock -= booking.CylinderCount;
            _distributorRepository.Update(distributor);

            booking.DeliveryAgentId = agentId;
            booking.Status = BookingStatuses.Assigned;
            _bookingRepository.Update(booking);

            await _bookingRepository.SaveChangesAsync();

            var updatedBooking = await _bookingRepository.GetBookingWithDetailsAsync(bookingId);
            return MapToDto(updatedBooking!);
        }

        public async Task<BookingResponseDto> UpdateDeliveryStatusAsync(int bookingId, string status, string agentUserId, string? otp = null)
        {
            var agents = await _deliveryAgentRepository.FindAsync(da => da.UserId == agentUserId);
            var agent = agents.FirstOrDefault();
            if (agent == null)
            {
                throw new InvalidOperationException("Delivery Agent profile not found.");
            }

            var booking = await _bookingRepository.GetBookingWithDetailsAsync(bookingId);
            if (booking == null)
            {
                throw new KeyNotFoundException("Booking not found.");
            }

            if (booking.DeliveryAgentId != agent.Id)
            {
                throw new InvalidOperationException("You are not authorized to update this delivery.");
            }

            if (status == BookingStatuses.OutForDelivery)
            {
                if (booking.Status != BookingStatuses.Assigned)
                {
                    throw new InvalidOperationException("Booking must be in 'Assigned' status to mark it 'OutForDelivery'.");
                }

                var random = new Random();
                booking.DeliveryOtp = random.Next(100000, 999999).ToString();
            }
            else if (status == BookingStatuses.Delivered)
            {
                if (booking.Status != BookingStatuses.OutForDelivery && booking.Status != BookingStatuses.Assigned)
                {
                    throw new InvalidOperationException("Booking must be 'Assigned' or 'OutForDelivery' to mark it 'Delivered'.");
                }

                if (string.IsNullOrEmpty(otp))
                {
                    throw new InvalidOperationException("Verification OTP is required to confirm doorstep delivery.");
                }

                if (booking.DeliveryOtp != otp)
                {
                    throw new InvalidOperationException("Invalid verification OTP. Please ask the customer for the correct OTP.");
                }

                booking.DeliveryDate = DateTime.UtcNow;
            }
            else if (status == BookingStatuses.DeliveryFailed)
            {
                if (booking.Status != BookingStatuses.OutForDelivery && booking.Status != BookingStatuses.Assigned)
                {
                    throw new InvalidOperationException("Booking must be 'Assigned' or 'OutForDelivery' to mark it 'DeliveryFailed'.");
                }
           
            }
            else
            {
                throw new ArgumentException("Invalid status transition for delivery agent.");
            }

            booking.Status = status;
            _bookingRepository.Update(booking);
            await _bookingRepository.SaveChangesAsync();

            var updatedBooking = await _bookingRepository.GetBookingWithDetailsAsync(bookingId);
            return MapToDto(updatedBooking!);
        }

        public async Task<BookingResponseDto?> GetBookingByIdAsync(int id)
        {
            var booking = await _bookingRepository.GetBookingWithDetailsAsync(id);
            if (booking == null) return null;
            return MapToDto(booking);
        }

        public async Task<BookingResponseDto> VerifyPaymentAndConfirmBookingAsync(VerifyPaymentDto model)
        {
            var booking = await _bookingRepository.GetBookingWithDetailsAsync(model.BookingId);
            if (booking == null)
            {
                throw new KeyNotFoundException("Booking record not found.");
            }

            if (booking.Status != BookingStatuses.PendingPayment)
            {
                throw new InvalidOperationException("This booking has already been processed or paid.");
            }

           
            bool isSignatureValid = _paymentService.VerifySignature(model.RazorpayOrderId, model.RazorpayPaymentId, model.RazorpaySignature);
            if (!isSignatureValid)
            {
                throw new InvalidOperationException("Invalid payment signature verification failed.");
            }

            var payment = new Payment
            {
                BookingId = booking.Id,
                RazorpayOrderId = model.RazorpayOrderId,
                RazorpayPaymentId = model.RazorpayPaymentId,
                RazorpaySignature = model.RazorpaySignature,
                Amount = booking.TotalAmount,
                PaymentDate = DateTime.UtcNow,
                Status = "Success"
            };

            await _paymentRepository.AddAsync(payment);

            booking.Status = BookingStatuses.Paid;
            _bookingRepository.Update(booking);

            await _bookingRepository.SaveChangesAsync();
            await _paymentRepository.SaveChangesAsync();

            var updatedBooking = await _bookingRepository.GetBookingWithDetailsAsync(booking.Id);
            return MapToDto(updatedBooking!);
        }

        public async Task<BookingResponseDto> CancelBookingAsync(int bookingId, string userId)
        {

            var customers = await _customerRepository.FindAsync(c => c.UserId == userId);
            var customer = customers.FirstOrDefault();
            if (customer == null)
            {
                throw new InvalidOperationException("Customer profile not found.");
            }

            var booking = await _bookingRepository.GetBookingWithDetailsAsync(bookingId);
            if (booking == null)
            {
                throw new KeyNotFoundException("Booking not found.");
            }

            if (booking.CustomerId != customer.Id)
            {
                throw new UnauthorizedAccessException("You are not authorized to cancel this booking.");
            }

          
            if (booking.Status != BookingStatuses.PendingPayment && booking.Status != BookingStatuses.Paid)
            {
                throw new InvalidOperationException(
                    $"Booking cannot be cancelled at this stage (current status: {booking.Status}). " +
                    "Only bookings that are pending payment or awaiting dispatch can be cancelled.");
            }

            if (booking.Status == BookingStatuses.Paid && booking.Distributor != null)
            {
                booking.Distributor.CurrentStock += booking.CylinderCount;
                _distributorRepository.Update(booking.Distributor);
            }

            booking.Status = BookingStatuses.Cancelled;
            _bookingRepository.Update(booking);
            await _bookingRepository.SaveChangesAsync();

            var updatedBooking = await _bookingRepository.GetBookingWithDetailsAsync(bookingId);
            return MapToDto(updatedBooking!);
        }

        public async Task<LpgBookingApi.Entities.DeliveryAgent?> GetDeliveryAgentByUserIdAsync(string userId)
        {
            var agents = await _deliveryAgentRepository.FindAsync(da => da.UserId == userId);
            return agents.FirstOrDefault();
        }

        private BookingResponseDto MapToDto(Booking booking)
        {
            return new BookingResponseDto
            {
                Id = booking.Id,
                CustomerEmail = booking.Customer?.User?.Email ?? string.Empty,
                ConnectionNumber = booking.Customer?.ConnectionNumber ?? string.Empty,
                DistributorId = booking.DistributorId,
                DistributorName = booking.Distributor?.AgencyName ?? "Unknown",
                DeliveryAgentId = booking.DeliveryAgentId,
                DeliveryAgentName = booking.DeliveryAgent?.Name ?? "Not Assigned",
                BookingDate = booking.BookingDate,
                DeliveryDate = booking.DeliveryDate,
                Status = booking.Status,
                CylinderCount = booking.CylinderCount,
                TotalAmount = booking.TotalAmount,
                RazorpayOrderId = booking.RazorpayOrderId,
                Address = booking.Customer?.Address ?? string.Empty,
                City = booking.Customer?.City ?? string.Empty,
                State = booking.Customer?.State ?? string.Empty,
                PinCode = booking.Customer?.PinCode ?? string.Empty,
                DeliveryOtp = booking.DeliveryOtp
            };
        }
    }
}
