'use client';

import { useTranslations } from 'next-intl';
import { Link } from '@/i18n/routing';

export default function Footer() {
  const t = useTranslations();

  return (
    <footer className="border-t bg-background">
      <div className="container mx-auto px-4 py-8">
        <div className="grid grid-cols-1 gap-8 md:grid-cols-4">
          <div>
            <h3 className="mb-4 text-lg font-semibold">{t('common.appName')}</h3>
            <p className="text-sm text-muted-foreground">
              {t('home.heroSubtitle')}
            </p>
          </div>

          <div>
            <h4 className="mb-4 text-sm font-semibold">{t('nav.services')}</h4>
            <ul className="space-y-2 text-sm text-muted-foreground">
              <li>
                <Link href="/services" className="hover:text-foreground">
                  {t('nav.services')}
                </Link>
              </li>
              <li>
                <Link href="/doctors" className="hover:text-foreground">
                  {t('nav.doctors')}
                </Link>
              </li>
            </ul>
          </div>

          <div>
            <h4 className="mb-4 text-sm font-semibold">{t('nav.about')}</h4>
            <ul className="space-y-2 text-sm text-muted-foreground">
              <li>
                <Link href="/about" className="hover:text-foreground">
                  {t('nav.about')}
                </Link>
              </li>
              <li>
                <Link href="/contact" className="hover:text-foreground">
                  {t('nav.contact')}
                </Link>
              </li>
            </ul>
          </div>

          <div>
            <h4 className="mb-4 text-sm font-semibold">{t('nav.contact')}</h4>
            <ul className="space-y-2 text-sm text-muted-foreground">
              <li>Email: info@clinic.com</li>
              <li>Tel: +355 69 123 4567</li>
            </ul>
          </div>
        </div>

        <div className="mt-8 border-t pt-8 text-center text-sm text-muted-foreground">
          <p>&copy; 2024 {t('common.appName')}. All rights reserved.</p>
        </div>
      </div>
    </footer>
  );
}
