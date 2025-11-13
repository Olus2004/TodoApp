import api from './api';

export const todoService = {
  async getAll() {
    const response = await api.get('/TodoTasks');
    return response.data;
  },

  async getById(id) {
    const response = await api.get(`/TodoTasks/${id}`);
    return response.data;
  },

  async create(todo) {
    const response = await api.post('/TodoTasks', todo);
    return response.data;
  },

  async update(id, todo) {
    await api.put(`/TodoTasks/${id}`, todo);
  },

  async delete(id) {
    await api.delete(`/TodoTasks/${id}`);
  }
};

