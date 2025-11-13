import api from './api';

export const teamService = {
  async getAll() {
    const response = await api.get('/Teams');
    return response.data;
  },

  async getById(id) {
    const response = await api.get(`/Teams/${id}`);
    return response.data;
  },

  async create(team) {
    const response = await api.post('/Teams', team);
    return response.data;
  },

  async update(id, team) {
    await api.put(`/Teams/${id}`, team);
  },

  async delete(id) {
    await api.delete(`/Teams/${id}`);
  }
};

