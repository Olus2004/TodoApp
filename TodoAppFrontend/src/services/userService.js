import api from './api';

export const userService = {
  async getAll() {
    const response = await api.get('/Users');
    return response.data;
  },

  async getById(id) {
    const response = await api.get(`/Users/${id}`);
    return response.data;
  },

  async create(user) {
    const response = await api.post('/Users', user);
    return response.data;
  },

  async update(id, user) {
    await api.put(`/Users/${id}`, user);
  },

  async delete(id) {
    await api.delete(`/Users/${id}`);
  }
};

