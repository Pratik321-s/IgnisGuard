import api from './api';

const bookingService = {
  createBooking: async (cylinderCount) => {
    const response = await api.post('/booking', { cylinderCount });
    return response.data;
  },

  getHistory: async () => {
    const response = await api.get('/booking/history');
    return response.data;
  },

  getBookingDetails: async (id) => {
    const response = await api.get(`/booking/${id}`);
    return response.data;
  },

  getDistributorBookings: async () => {
    const response = await api.get('/distributor/bookings');
    return response.data;
  },

  assignAgent: async (bookingId, agentId) => {
    const response = await api.post(`/distributor/bookings/${bookingId}/assign`, { agentId });
    return response.data;
  },

  getAgentDeliveries: async () => {
    const response = await api.get('/deliveryagent/deliveries');
    return response.data;
  },

  updateDeliveryStatus: async (bookingId, status, otp = null) => {
    const response = await api.post(`/deliveryagent/deliveries/${bookingId}/status`, { status, otp });
    return response.data;
  },

  getAgentProfile: async () => {
    const response = await api.get('/deliveryagent/profile');
    return response.data;
  },

  cancelBooking: async (bookingId) => {
    const response = await api.post(`/booking/${bookingId}/cancel`);
    return response.data;
  },

  getAllBookings: async () => {
    const response = await api.get('/admin/bookings');
    return response.data;
  },
};

export default bookingService;
