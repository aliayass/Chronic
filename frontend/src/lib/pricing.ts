// Pricing plans and price math. Pure TS (no DOM/Next) so the mobile app can reuse it.
// Not rendered yet: the landing pricing section was removed in Faz 2.5 until paid features exist.

export type Plan = {
  id: 'free' | 'pro' | 'founder';
  name: string;
  desc: string;
  /** Price per month when billed monthly, in USD. */
  monthlyPrice: number;
  /** Total price when billed yearly, in USD. */
  yearlyPrice: number;
  /** Sold only as a yearly plan; the monthly toggle does not apply. */
  yearlyOnly?: boolean;
  color: string;
  popular?: boolean;
  badge?: string;
  features: string[];
  cta: string;
  href: string;
};

export const plans: Plan[] = [
  {
    id: 'free',
    name: 'Ücretsiz',
    desc: 'Başlamak için her şey',
    monthlyPrice: 0,
    yearlyPrice: 0,
    color: '#00d4a8',
    features: ['Sınırsız not ve görev', '5 aktif proje', 'Günlük ve ruh hali takibi', 'Ayda 20 AI isteği'],
    cta: 'Ücretsiz Başla',
    href: '/register',
  },
  {
    id: 'pro',
    name: 'Pro',
    desc: 'Görevler ve AI destekli günlük, tek uygun fiyata',
    monthlyPrice: 3.99,
    yearlyPrice: 29.99,
    color: '#7c5cff',
    popular: true,
    features: [
      'Sınırsız proje',
      'AI asistan (ayda 300 istek)',
      'AI haftalık değerlendirme',
      'Ruh hali ve verimlilik içgörüleri',
      'Takvim ve zaman bloklama',
      'Otomatik yedek ve sürüm geçmişi',
      'Tam dışa aktarım',
    ],
    cta: "Pro'ya Geç",
    href: '/register?plan=pro',
  },
  {
    id: 'founder',
    name: 'Kurucu Üye',
    desc: 'İlk 1.000 kullanıcıya özel',
    monthlyPrice: 0,
    yearlyPrice: 19.99,
    yearlyOnly: true,
    color: '#a78bfa',
    badge: 'Sınırlı',
    features: ["Pro'nun her şeyi", 'Fiyat ömür boyu sabit', 'Yeni özelliklere erken erişim', 'Topluluk kanalına davet'],
    cta: 'Kurucu Üye Ol',
    href: '/register?plan=founder',
  },
];

export type DisplayPrice = {
  /** Amount shown as the big "/ay" number. */
  perMonth: number;
  /** Total billed once a year, or null for monthly billing. */
  billedYearly: number | null;
};

export function getDisplayPrice(plan: Plan, isYearly: boolean): DisplayPrice {
  if (isYearly || plan.yearlyOnly) {
    return { perMonth: plan.yearlyPrice / 12, billedYearly: plan.yearlyPrice };
  }
  return { perMonth: plan.monthlyPrice, billedYearly: null };
}

/** Whole-percent saving of yearly billing versus paying monthly for 12 months. */
export function yearlySavingPercent(plan: Plan): number {
  const monthlyTotal = plan.monthlyPrice * 12;
  if (monthlyTotal <= 0) return 0;
  return Math.round((1 - plan.yearlyPrice / monthlyTotal) * 100);
}

export function formatUsd(value: number): string {
  return `$${value.toFixed(2)}`;
}
