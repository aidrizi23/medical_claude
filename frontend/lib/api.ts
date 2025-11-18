import axios from 'axios';
import type {
  AuthResponse,
  LoginData,
  RegisterData,
  Doctor,
  Service,
  Appointment,
  AvailableSlot,
  CreateAppointmentData
} from '@/types';

const API_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000/api';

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

// Auth API
export const authAPI = {
  login: async (data: LoginData): Promise<AuthResponse> => {
    const response = await api.post<AuthResponse>('/auth/login', data);
    return response.data;
  },

  register: async (data: RegisterData): Promise<AuthResponse> => {
    const response = await api.post<AuthResponse>('/auth/register', data);
    return response.data;
  },
};

// Doctors API
export const doctorsAPI = {
  getAll: async (): Promise<Doctor[]> => {
    const response = await api.get<Doctor[]>('/doctors');
    return response.data;
  },

  getById: async (id: number): Promise<Doctor> => {
    const response = await api.get<Doctor>(`/doctors/${id}`);
    return response.data;
  },
};

// Services API
export const servicesAPI = {
  getAll: async (): Promise<Service[]> => {
    const response = await api.get<Service[]>('/services');
    return response.data;
  },

  getById: async (id: number): Promise<Service> => {
    const response = await api.get<Service>(`/services/${id}`);
    return response.data;
  },
};

// Appointments API
export const appointmentsAPI = {
  getMyAppointments: async (): Promise<Appointment[]> => {
    const response = await api.get<Appointment[]>('/appointments/my-appointments');
    return response.data;
  },

  getAll: async (params?: {
    date?: string;
    doctorId?: number;
    status?: string;
  }): Promise<Appointment[]> => {
    const response = await api.get<Appointment[]>('/appointments', { params });
    return response.data;
  },

  getById: async (id: number): Promise<Appointment> => {
    const response = await api.get<Appointment>(`/appointments/${id}`);
    return response.data;
  },

  create: async (data: CreateAppointmentData): Promise<Appointment> => {
    const response = await api.post<Appointment>('/appointments', data);
    return response.data;
  },

  updateStatus: async (id: number, status: string, reason?: string): Promise<void> => {
    await api.patch(`/appointments/${id}/status`, { status, cancellationReason: reason });
  },

  getAvailableSlots: async (
    doctorId: number,
    serviceId: number,
    date: string
  ): Promise<AvailableSlot[]> => {
    const response = await api.get<AvailableSlot[]>('/appointments/available-slots', {
      params: { doctorId, serviceId, date },
    });
    return response.data;
  },
};

export default api;
