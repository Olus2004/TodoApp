import api from './api';

export const reminderService = {
  async getAll() {
    const response = await api.get('/TodoReminders');
    return response.data;
  },

  async getById(id) {
    const response = await api.get(`/TodoReminders/${id}`);
    return response.data;
  },

  async getByTask(taskId) {
    const response = await api.get(`/TodoReminders/task/${taskId}`);
    return response.data;
  },

  async getByUser(userId) {
    const response = await api.get(`/TodoReminders/user/${userId}`);
    return response.data;
  },

  async getUpcoming(userId) {
    const response = await api.get(`/TodoReminders/user/${userId}/upcoming`);
    return response.data;
  },

  async create(reminder) {
    const response = await api.post('/TodoReminders', reminder);
    return response.data;
  },

  async update(id, reminder) {
    await api.put(`/TodoReminders/${id}`, reminder);
  },

  async markAsSent(id) {
    await api.put(`/TodoReminders/${id}/mark-sent`);
  },

  async delete(id) {
    await api.delete(`/TodoReminders/${id}`);
  }
};

