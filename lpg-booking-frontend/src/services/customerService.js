import api from './api';

const customerService = {
  getProfile: async () => {
    const response = await api.get('/customer/profile');
    return response.data;
  },

  completeProfile: async (profileData) => {
    const response = await api.post('/customer/profile', profileData);
    return response.data;
  },

  getDistributors: async () => {
    const response = await api.get('/customer/distributors');
    return response.data;
  },
};

export default customerService;
