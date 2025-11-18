export interface User {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  role: string;
}

export interface AuthResponse {
  token: string;
  user: User;
}

export interface Doctor {
  id: number;
  userId: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  specialization: string;
  biography?: string;
  education?: string;
  yearsOfExperience: number;
  imageUrl?: string;
  isAvailable: boolean;
  services: Service[];
  schedules: DoctorSchedule[];
}

export interface Service {
  id: number;
  nameSq: string;
  nameEn: string;
  nameIt: string;
  descriptionSq?: string;
  descriptionEn?: string;
  descriptionIt?: string;
  price: number;
  durationMinutes: number;
  isActive: boolean;
}

export interface DoctorSchedule {
  id: number;
  doctorId: number;
  dayOfWeek: number;
  dayName: string;
  startTime: string;
  endTime: string;
  isAvailable: boolean;
}

export interface Appointment {
  id: number;
  patientId: number;
  patientName: string;
  patientEmail: string;
  patientPhone: string;
  doctorId: number;
  doctorName: string;
  doctorSpecialization: string;
  serviceId: number;
  serviceName: string;
  appointmentDate: string;
  appointmentTime: string;
  durationMinutes: number;
  status: string;
  notes?: string;
  createdAt: string;
}

export interface AvailableSlot {
  date: string;
  time: string;
  isAvailable: boolean;
}

export interface RegisterData {
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  password: string;
}

export interface LoginData {
  email: string;
  password: string;
}

export interface CreateAppointmentData {
  doctorId: number;
  serviceId: number;
  appointmentDate: string;
  appointmentTime: string;
  notes?: string;
}
