import api from './api';

export const calendarService = {
  async getAll() {
    const response = await api.get('/CalendarEvents');
    return response.data;
  },

  async getById(id) {
    const response = await api.get(`/CalendarEvents/${id}`);
    return response.data;
  },

  async getByUser(userId) {
    const response = await api.get(`/CalendarEvents/user/${userId}`);
    return response.data;
  },

  async getByDate(userId, date) {
    const dateString = date.toISOString().split('T')[0];
    const response = await api.get(`/CalendarEvents/user/${userId}/date/${dateString}`);
    return response.data;
  },

  async getByDateRange(userId, startDate, endDate) {
    const start = startDate.toISOString().split('T')[0];
    const end = endDate.toISOString().split('T')[0];
    const response = await api.get(`/CalendarEvents/user/${userId}/range?startDate=${start}&endDate=${end}`);
    return response.data;
  },

  async create(event) {
    const response = await api.post('/CalendarEvents', event);
    return response.data;
  },

  async update(id, event) {
    await api.put(`/CalendarEvents/${id}`, event);
  },

  async delete(id) {
    await api.delete(`/CalendarEvents/${id}`);
  }
};

