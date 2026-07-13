import api from './api';

const distributorService = {
  getProfile: async () => {
    const response = await api.get('/distributor/profile');
    return response.data;
  },

  completeProfile: async (profileData) => {
    const response = await api.post('/distributor/profile', profileData);
    return response.data;
  },

  getAgents: async () => {
    const response = await api.get('/distributor/agents');
    return response.data;
  },

  addAgent: async (agentData) => {
    const response = await api.post('/distributor/agents', agentData);
    return response.data;
  },

  deleteAgent: async (id) => {
    const response = await api.delete(`/distributor/agents/${id}`);
    return response.data;
  },
};

export default distributorService;
