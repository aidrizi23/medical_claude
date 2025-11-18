'use client';

import { useEffect, useState } from 'react';
import { useTranslations, useLocale } from 'next-intl';
import { servicesAPI } from '@/lib/api';
import type { Service } from '@/types';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';

export default function ServicesPage() {
  const t = useTranslations();
  const locale = useLocale();
  const [services, setServices] = useState<Service[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    loadServices();
  }, []);

  const loadServices = async () => {
    try {
      const data = await servicesAPI.getAll();
      setServices(data);
    } catch (error) {
      console.error('Failed to load services:', error);
    } finally {
      setIsLoading(false);
    }
  };

  const getServiceName = (service: Service) => {
    if (locale === 'sq') return service.nameSq;
    if (locale === 'en') return service.nameEn;
    return service.nameIt;
  };

  const getServiceDescription = (service: Service) => {
    if (locale === 'sq') return service.descriptionSq;
    if (locale === 'en') return service.descriptionEn;
    return service.descriptionIt;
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
        <h1 className="mb-4 text-4xl font-bold">{t('services.title')}</h1>
        <p className="text-xl text-muted-foreground">
          Shërbime mjekësore të cilësisë së lartë për të gjithë
        </p>
      </div>

      <div className="grid gap-6 md:grid-cols-2 lg:grid-cols-3">
        {services.map((service) => (
          <Card key={service.id}>
            <CardHeader>
              <CardTitle>{getServiceName(service)}</CardTitle>
              <CardDescription>{getServiceDescription(service)}</CardDescription>
            </CardHeader>
            <CardContent>
              <div className="space-y-2">
                <div className="flex items-center justify-between">
                  <span className="text-sm text-muted-foreground">{t('services.price')}:</span>
                  <span className="font-semibold">€{service.price.toFixed(2)}</span>
                </div>
                <div className="flex items-center justify-between">
                  <span className="text-sm text-muted-foreground">{t('services.duration')}:</span>
                  <span className="font-semibold">
                    {service.durationMinutes} {t('services.minutes')}
                  </span>
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>

      {services.length === 0 && (
        <div className="py-12 text-center">
          <p className="text-muted-foreground">No services available at the moment.</p>
        </div>
      )}
    </div>
  );
}
