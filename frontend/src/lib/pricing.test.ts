import { describe, expect, it } from 'vitest';
import { formatUsd, getDisplayPrice, plans, yearlySavingPercent, type Plan } from '@/lib/pricing';

const byId = (id: Plan['id']) => {
  const plan = plans.find((p) => p.id === id);
  if (!plan) throw new Error(`missing plan ${id}`);
  return plan;
};

describe('getDisplayPrice', () => {
  it('shows the monthly price with no yearly bill on monthly billing', () => {
    expect(getDisplayPrice(byId('pro'), false)).toEqual({ perMonth: 3.99, billedYearly: null });
  });

  it('divides the yearly price by 12 on yearly billing', () => {
    const price = getDisplayPrice(byId('pro'), true);
    expect(price.billedYearly).toBe(29.99);
    expect(price.perMonth).toBeCloseTo(29.99 / 12);
  });

  it('always uses yearly billing for yearly-only plans', () => {
    expect(getDisplayPrice(byId('founder'), false).billedYearly).toBe(19.99);
  });

  it('keeps the free plan at zero', () => {
    expect(getDisplayPrice(byId('free'), true).perMonth).toBe(0);
  });
});

describe('yearlySavingPercent', () => {
  it('computes the Pro yearly saving', () => {
    expect(yearlySavingPercent(byId('pro'))).toBe(37);
  });

  it('returns 0 when there is no monthly price', () => {
    expect(yearlySavingPercent(byId('founder'))).toBe(0);
  });
});

describe('formatUsd', () => {
  it('formats with two decimals', () => {
    expect(formatUsd(29.99 / 12)).toBe('$2.50');
    expect(formatUsd(3.99)).toBe('$3.99');
  });
});
