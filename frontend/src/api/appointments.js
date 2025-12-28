import api from './client';

export const fetchTodayAppointments = async () => {
  const response = await api.get('/appointments/today');
  return response.data;
};

export const fetchAllAppointments = async () => {
  const response = await api.get('/appointments');
  return response.data;
};

export const createAppointment = async (payload) => {
  const response = await api.post('/appointments', payload);
  return response.data;
};

