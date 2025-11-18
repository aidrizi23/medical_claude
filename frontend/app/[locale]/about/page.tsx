import { useTranslations } from 'next-intl';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';

export default function AboutPage() {
  const t = useTranslations();

  return (
    <div className="container mx-auto px-4 py-12">
      <div className="mx-auto max-w-4xl">
        <h1 className="mb-8 text-4xl font-bold">{t('nav.about')}</h1>

        <div className="space-y-6">
          <Card>
            <CardHeader>
              <CardTitle>Rreth Klinikës Sonë</CardTitle>
            </CardHeader>
            <CardContent className="prose max-w-none">
              <p>
                Klinika jonë është një institucion shëndetësor modern që ofron shërbime
                mjekësore të cilësisë së lartë për të gjithë pacientët. Me një ekip të
                kualifikuar mjekësh dhe teknologji të avancuar, ne jemi të përkushtuar
                për të ofruar kujdesin më të mirë të mundshëm.
              </p>
              <p>
                Misioni ynë është të sigurojmë që çdo pacient të marrë vëmendjen e
                personalizuar që meriton, në një mjedis të rehatshëm dhe profesional.
              </p>
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <CardTitle>Vlerat Tona</CardTitle>
            </CardHeader>
            <CardContent>
              <ul className="space-y-2">
                <li className="flex items-start gap-2">
                  <span className="text-primary">✓</span>
                  <span>Profesionalizëm dhe kompetencë</span>
                </li>
                <li className="flex items-start gap-2">
                  <span className="text-primary">✓</span>
                  <span>Kujdes i personalizuar për çdo pacient</span>
                </li>
                <li className="flex items-start gap-2">
                  <span className="text-primary">✓</span>
                  <span>Teknologji dhe pajisje moderne</span>
                </li>
                <li className="flex items-start gap-2">
                  <span className="text-primary">✓</span>
                  <span>Transparencë dhe integritet</span>
                </li>
              </ul>
            </CardContent>
          </Card>
        </div>
      </div>
    </div>
  );
}
