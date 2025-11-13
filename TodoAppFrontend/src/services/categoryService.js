import api from './api';

export const categoryService = {
  async getAll() {
    const response = await api.get('/TodoCategories');
    return response.data;
  },

  async getById(id) {
    const response = await api.get(`/TodoCategories/${id}`);
    return response.data;
  },

  async create(category) {
    const response = await api.post('/TodoCategories', category);
    return response.data;
  },

  async update(id, category) {
    await api.put(`/TodoCategories/${id}`, category);
  },

  async delete(id) {
    await api.delete(`/TodoCategories/${id}`);
  }
};

