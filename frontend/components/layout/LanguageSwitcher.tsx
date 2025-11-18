'use client';

import { useParams } from 'next/navigation';
import { usePathname, useRouter } from '@/i18n/routing';
import { Select } from '@/components/ui/select';

export default function LanguageSwitcher() {
  const params = useParams();
  const pathname = usePathname();
  const router = useRouter();

  const handleChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    const newLocale = e.target.value;
    router.push(pathname, { locale: newLocale });
  };

  return (
    <Select value={params.locale as string} onChange={handleChange} className="w-20">
      <option value="sq">SQ</option>
      <option value="en">EN</option>
      <option value="it">IT</option>
    </Select>
  );
}
