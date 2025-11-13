import api from './api';

export const notificationService = {
  async getAll() {
    const response = await api.get('/Notifications');
    return response.data;
  },

  async getById(id) {
    const response = await api.get(`/Notifications/${id}`);
    return response.data;
  },

  async getByUser(userId) {
    const response = await api.get(`/Notifications/user/${userId}`);
    return response.data;
  },

  async getUnread(userId) {
    const response = await api.get(`/Notifications/user/${userId}/unread`);
    return response.data;
  },

  async create(notification) {
    const response = await api.post('/Notifications', notification);
    return response.data;
  },

  async update(id, notification) {
    await api.put(`/Notifications/${id}`, notification);
  },

  async markAsRead(id) {
    await api.put(`/Notifications/${id}/mark-read`);
  },

  async delete(id) {
    await api.delete(`/Notifications/${id}`);
  }
};

