import api from './api';

export const projectService = {
  async getAll() {
    const response = await api.get('/Projects');
    return response.data;
  },

  async getById(id) {
    const response = await api.get(`/Projects/${id}`);
    return response.data;
  },

  async create(project) {
    const response = await api.post('/Projects', project);
    return response.data;
  },

  async update(id, project) {
    await api.put(`/Projects/${id}`, project);
  },

  async delete(id) {
    await api.delete(`/Projects/${id}`);
  }
};

