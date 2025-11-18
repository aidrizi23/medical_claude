'use client';

import { useEffect, useState } from 'react';
import { useTranslations, useLocale } from 'next-intl';
import { Link } from '@/i18n/routing';
import { doctorsAPI } from '@/lib/api';
import type { Doctor } from '@/types';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';

export default function DoctorsPage() {
  const t = useTranslations();
  const locale = useLocale();
  const [doctors, setDoctors] = useState<Doctor[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    loadDoctors();
  }, []);

  const loadDoctors = async () => {
    try {
      const data = await doctorsAPI.getAll();
      setDoctors(data);
    } catch (error) {
      console.error('Failed to load doctors:', error);
    } finally {
      setIsLoading(false);
    }
  };

  const getServiceName = (service: any) => {
    if (locale === 'sq') return service.nameSq;
    if (locale === 'en') return service.nameEn;
    return service.nameIt;
  };

  if (isLoading) {
    return (
      <div className="container mx-auto flex min-h-screen items-center justify-center px-4 py-12">
        <p>{t('common.loading')}</p>
      </div>
    );
  }

  return (
    <div className="container mx-auto px-4 py-12">
      <div className="mb-8">
        <h1 className="mb-4 text-4xl font-bold">{t('doctors.title')}</h1>
        <p className="text-xl text-muted-foreground">
          Mjekë të kualifikuar dhe të dedikuar për shëndetin tuaj
        </p>
      </div>

      <div className="grid gap-6 md:grid-cols-2 lg:grid-cols-3">
        {doctors.map((doctor) => (
          <Card key={doctor.id}>
            <CardHeader>
              {doctor.imageUrl && (
                <div className="mb-4 h-48 overflow-hidden rounded-lg bg-muted">
                  <img
                    src={doctor.imageUrl}
                    alt={`${doctor.firstName} ${doctor.lastName}`}
                    className="h-full w-full object-cover"
                  />
                </div>
              )}
              <CardTitle>
                Dr. {doctor.firstName} {doctor.lastName}
              </CardTitle>
              <CardDescription>{doctor.specialization}</CardDescription>
            </CardHeader>
            <CardContent className="space-y-4">
              {doctor.biography && (
                <p className="text-sm text-muted-foreground line-clamp-3">
                  {doctor.biography}
                </p>
              )}

              <div className="space-y-2">
                <div className="flex items-center gap-2 text-sm">
                  <svg className="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M21 13.255A23.931 23.931 0 0112 15c-3.183 0-6.22-.62-9-1.745M16 6V4a2 2 0 00-2-2h-4a2 2 0 00-2 2v2m4 6h.01M5 20h14a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
                  </svg>
                  <span>{doctor.yearsOfExperience} {t('doctors.experience')}</span>
                </div>

                {doctor.services.length > 0 && (
                  <div>
                    <p className="mb-2 text-sm font-semibold">{t('nav.services')}:</p>
                    <div className="flex flex-wrap gap-2">
                      {doctor.services.slice(0, 3).map((service) => (
                        <span
                          key={service.id}
                          className="rounded-full bg-primary/10 px-3 py-1 text-xs"
                        >
                          {getServiceName(service)}
                        </span>
                      ))}
                    </div>
                  </div>
                )}
              </div>

              <Link href={`/booking?doctorId=${doctor.id}`}>
                <Button className="w-full">{t('doctors.bookAppointment')}</Button>
              </Link>
            </CardContent>
          </Card>
        ))}
      </div>

      {doctors.length === 0 && (
        <div className="py-12 text-center">
          <p className="text-muted-foreground">No doctors available at the moment.</p>
        </div>
      )}
    </div>
  );
}
