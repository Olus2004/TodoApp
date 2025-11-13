import api from './api';

export const commentService = {
  async getAll() {
    const response = await api.get('/TodoComments');
    return response.data;
  },

  async getById(id) {
    const response = await api.get(`/TodoComments/${id}`);
    return response.data;
  },

  async getByTask(taskId) {
    const response = await api.get(`/TodoComments/task/${taskId}`);
    return response.data;
  },

  async create(comment) {
    const response = await api.post('/TodoComments', comment);
    return response.data;
  },

  async update(id, comment) {
    await api.put(`/TodoComments/${id}`, comment);
  },

  async delete(id) {
    await api.delete(`/TodoComments/${id}`);
  }
};

