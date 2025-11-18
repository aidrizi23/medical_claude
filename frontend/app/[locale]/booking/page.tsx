'use client';

import { useEffect, useState } from 'react';
import { useSearchParams, useRouter } from 'next/navigation';
import { useTranslations, useLocale } from 'next-intl';
import { useAuth } from '@/contexts/AuthContext';
import { doctorsAPI, servicesAPI, appointmentsAPI } from '@/lib/api';
import type { Doctor, Service, AvailableSlot } from '@/types';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select } from '@/components/ui/select';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';

export default function BookingPage() {
  const t = useTranslations();
  const locale = useLocale();
  const router = useRouter();
  const searchParams = useSearchParams();
  const { user } = useAuth();

  const [doctors, setDoctors] = useState<Doctor[]>([]);
  const [services, setServices] = useState<Service[]>([]);
  const [availableSlots, setAvailableSlots] = useState<AvailableSlot[]>([]);

  const [selectedDoctorId, setSelectedDoctorId] = useState<number>(
    parseInt(searchParams.get('doctorId') || '0')
  );
  const [selectedServiceId, setSelectedServiceId] = useState<number>(0);
  const [selectedDate, setSelectedDate] = useState<string>('');
  const [selectedTime, setSelectedTime] = useState<string>('');
  const [notes, setNotes] = useState<string>('');

  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState(false);

  useEffect(() => {
    loadDoctorsAndServices();
  }, []);

  useEffect(() => {
    if (selectedDoctorId && selectedServiceId && selectedDate) {
      loadAvailableSlots();
    }
  }, [selectedDoctorId, selectedServiceId, selectedDate]);

  const loadDoctorsAndServices = async () => {
    try {
      const [doctorsData, servicesData] = await Promise.all([
        doctorsAPI.getAll(),
        servicesAPI.getAll(),
      ]);
      setDoctors(doctorsData);
      setServices(servicesData);
    } catch (error) {
      console.error('Failed to load data:', error);
    }
  };

  const loadAvailableSlots = async () => {
    try {
      const slots = await appointmentsAPI.getAvailableSlots(
        selectedDoctorId,
        selectedServiceId,
        selectedDate
      );
      setAvailableSlots(slots);
    } catch (error) {
      console.error('Failed to load available slots:', error);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!user) {
      router.push('/login');
      return;
    }

    setError('');
    setIsLoading(true);

    try {
      await appointmentsAPI.create({
        doctorId: selectedDoctorId,
        serviceId: selectedServiceId,
        appointmentDate: selectedDate,
        appointmentTime: selectedTime,
        notes,
      });

      setSuccess(true);
      setTimeout(() => {
        router.push('/appointments');
      }, 2000);
    } catch (err: any) {
      setError(err.response?.data?.message || t('booking.bookingError'));
    } finally {
      setIsLoading(false);
    }
  };

  const getServiceName = (service: Service) => {
    if (locale === 'sq') return service.nameSq;
    if (locale === 'en') return service.nameEn;
    return service.nameIt;
  };

  const getMinDate = () => {
    const tomorrow = new Date();
    tomorrow.setDate(tomorrow.getDate() + 1);
    return tomorrow.toISOString().split('T')[0];
  };

  if (success) {
    return (
      <div className="container mx-auto flex min-h-screen items-center justify-center px-4 py-12">
        <Card className="w-full max-w-md">
          <CardHeader>
            <CardTitle>{t('common.success')}</CardTitle>
            <CardDescription>{t('booking.bookingSuccess')}</CardDescription>
          </CardHeader>
        </Card>
      </div>
    );
  }

  return (
    <div className="container mx-auto px-4 py-12">
      <div className="mx-auto max-w-2xl">
        <Card>
          <CardHeader>
            <CardTitle>{t('booking.title')}</CardTitle>
            <CardDescription>Plotësoni formularin për të rezervuar një vizitë</CardDescription>
          </CardHeader>
          <CardContent>
            <form onSubmit={handleSubmit} className="space-y-6">
              {error && (
                <div className="rounded-md bg-destructive/10 p-3 text-sm text-destructive">
                  {error}
                </div>
              )}

              <div className="space-y-2">
                <Label htmlFor="doctor">{t('booking.selectDoctor')}</Label>
                <Select
                  id="doctor"
                  value={selectedDoctorId}
                  onChange={(e) => setSelectedDoctorId(parseInt(e.target.value))}
                  required
                >
                  <option value="">-- {t('booking.selectDoctor')} --</option>
                  {doctors.map((doctor) => (
                    <option key={doctor.id} value={doctor.id}>
                      Dr. {doctor.firstName} {doctor.lastName} - {doctor.specialization}
                    </option>
                  ))}
                </Select>
              </div>

              <div className="space-y-2">
                <Label htmlFor="service">{t('booking.selectService')}</Label>
                <Select
                  id="service"
                  value={selectedServiceId}
                  onChange={(e) => setSelectedServiceId(parseInt(e.target.value))}
                  required
                >
                  <option value="">-- {t('booking.selectService')} --</option>
                  {services.map((service) => (
                    <option key={service.id} value={service.id}>
                      {getServiceName(service)} - €{service.price}
                    </option>
                  ))}
                </Select>
              </div>

              <div className="space-y-2">
                <Label htmlFor="date">{t('booking.selectDate')}</Label>
                <Input
                  id="date"
                  type="date"
                  min={getMinDate()}
                  value={selectedDate}
                  onChange={(e) => setSelectedDate(e.target.value)}
                  required
                />
              </div>

              {availableSlots.length > 0 && (
                <div className="space-y-2">
                  <Label htmlFor="time">{t('booking.selectTime')}</Label>
                  <div className="grid grid-cols-3 gap-2">
                    {availableSlots.map((slot) => (
                      <button
                        key={slot.time}
                        type="button"
                        onClick={() => setSelectedTime(slot.time)}
                        disabled={!slot.isAvailable}
                        className={`rounded-md border p-2 text-sm ${
                          selectedTime === slot.time
                            ? 'border-primary bg-primary text-primary-foreground'
                            : slot.isAvailable
                            ? 'border-input hover:bg-accent'
                            : 'cursor-not-allowed opacity-50'
                        }`}
                      >
                        {slot.time}
                      </button>
                    ))}
                  </div>
                </div>
              )}

              {selectedDate && selectedDoctorId && selectedServiceId && availableSlots.length === 0 && (
                <div className="rounded-md bg-muted p-4 text-sm">
                  {t('booking.noSlotsAvailable')}
                </div>
              )}

              <div className="space-y-2">
                <Label htmlFor="notes">{t('booking.notes')}</Label>
                <Input
                  id="notes"
                  value={notes}
                  onChange={(e) => setNotes(e.target.value)}
                  placeholder="Shënime shtesë..."
                />
              </div>

              <Button type="submit" className="w-full" disabled={isLoading || !selectedTime}>
                {isLoading ? t('common.loading') : t('booking.confirmBooking')}
              </Button>
            </form>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
