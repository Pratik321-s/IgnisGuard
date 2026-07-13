using LpgBookingApi.DTOs.Distributor;
using LpgBookingApi.Entities;

namespace LpgBookingApi.Services
{
    public interface IDistributorService
    {
        Task<Distributor?> GetProfileByUserIdAsync(string userId);
        Task<Distributor> CompleteProfileAsync(string userId, CompleteDistributorProfileDto model);
        Task<IEnumerable<DeliveryAgent>> GetDeliveryAgentsAsync(string distributorUserId);
        Task<DeliveryAgent> AddDeliveryAgentAsync(string distributorUserId, CreateDeliveryAgentDto model);
        Task DeleteDeliveryAgentAsync(string distributorUserId, int agentId);
    }
}
