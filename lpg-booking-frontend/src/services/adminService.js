import api from './api';

const adminService = {
  getDistributors: async () => {
    const response = await api.get('/admin/distributors');
    return response.data;
  },

  getCustomers: async () => {
    const response = await api.get('/admin/customers');
    return response.data;
  },

  getAgents: async () => {
    const response = await api.get('/admin/agents');
    return response.data;
  },

  adjustStock: async (distributorId, stockCount) => {
    const response = await api.post(`/admin/distributors/${distributorId}/stock`, stockCount);
    return response.data;
  },

  deleteCustomer: async (id) => {
    const response = await api.delete(`/admin/customers/${id}`);
    return response.data;
  },

  deleteDistributor: async (id) => {
    const response = await api.delete(`/admin/distributors/${id}`);
    return response.data;
  },
};

export default adminService;
