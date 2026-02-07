import axios from 'axios';

const API_URL = import.meta.env.VITE_API_URL || 'https://localhost:7001/api';

const api = axios.create({
  baseURL: API_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add token to requests
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Auth
export const authService = {
  register: (data) => api.post('/auth/register', data),
  login: (data) => api.post('/auth/login', data),
};

// Categories
export const categoryService = {
  getAll: () => api.get('/categories'),
};

// Budgets
export const budgetService = {
  getAll: () => api.get('/budgets'),
  getByMonth: (month, year) => api.get(`/budgets/month/${month}/year/${year}`),
  create: (data) => api.post('/budgets', data),
  update: (id, data) => api.put(`/budgets/${id}`, data),
  delete: (id) => api.delete(`/budgets/${id}`),
};

// Expenses
export const expenseService = {
  getAll: () => api.get('/expenses'),
  getByMonth: (month, year) => api.get(`/expenses/month/${month}/year/${year}`),
  getAnalytics: (month, year) => api.get(`/expenses/analytics/month/${month}/year/${year}`),
  create: (data) => api.post('/expenses', data),
  update: (id, data) => api.put(`/expenses/${id}`, data),
  delete: (id) => api.delete(`/expenses/${id}`),
};

export default api;
