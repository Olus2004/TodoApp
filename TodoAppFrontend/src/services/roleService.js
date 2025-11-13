import api from './api';

export const roleService = {
  async getAll() {
    const response = await api.get('/Roles');
    return response.data;
  },

  async getById(id) {
    const response = await api.get(`/Roles/${id}`);
    return response.data;
  },

  async create(role) {
    const response = await api.post('/Roles', role);
    return response.data;
  },

  async update(id, role) {
    await api.put(`/Roles/${id}`, role);
  },

  async delete(id) {
    await api.delete(`/Roles/${id}`);
  }
};

