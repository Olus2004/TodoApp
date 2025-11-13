import api from './api';

export const milestoneService = {
  async getAll() {
    const response = await api.get('/Milestones');
    return response.data;
  },

  async getById(id) {
    const response = await api.get(`/Milestones/${id}`);
    return response.data;
  },

  async getByProject(projectId) {
    const response = await api.get(`/Milestones/project/${projectId}`);
    return response.data;
  },

  async create(milestone) {
    const response = await api.post('/Milestones', milestone);
    return response.data;
  },

  async update(id, milestone) {
    await api.put(`/Milestones/${id}`, milestone);
  },

  async complete(id) {
    await api.put(`/Milestones/${id}/complete`);
  },

  async delete(id) {
    await api.delete(`/Milestones/${id}`);
  }
};

