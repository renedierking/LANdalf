import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { formatAgo, localToUtc, parseDays, utcToLocal } from './time';

// vite.config.ts runs the tests in Europe/Berlin
describe('schedule conversion', () => {
  beforeEach(() => void vi.useFakeTimers());
  afterEach(() => void vi.useRealTimers());

  it.each([
    // now, local, UTC
    ['2026-01-14T12:00:00Z', { time: '08:00', days: [1, 5] }, { time: '07:00', days: [1, 5] }],
    ['2026-07-15T12:00:00Z', { time: '08:00', days: [1, 5] }, { time: '06:00', days: [1, 5] }],
    ['2026-01-14T12:00:00Z', { time: '00:30', days: [0, 1] }, { time: '23:30', days: [0, 6] }],
    ['2026-01-14T12:00:00Z', { time: '00:30', days: [] }, { time: '23:30', days: [] }],
    // Sunday: weekday numbers wrap around
    ['2026-01-18T12:00:00Z', { time: '00:30', days: [0] }, { time: '23:30', days: [6] }],
    // Local date and UTC date differ right now
    ['2026-01-14T23:30:00Z', { time: '00:30', days: [3] }, { time: '23:30', days: [2] }]
  ])('at %s: %o is %o', (now, local, utc) => {
    vi.setSystemTime(now);
    expect(localToUtc(local)).toEqual(utc);
    expect(utcToLocal(utc)).toEqual(local);
  });
});

it('parses stored days', () => {
  expect(parseDays('1, 5')).toEqual([1, 5]);
  expect(parseDays(null)).toEqual([]);
  expect(parseDays('')).toEqual([]);
});

it.each([
  ['2026-01-01T11:59:30Z', 'just now'],
  ['2026-01-01T12:00:05Z', 'just now'], // clock skew between server and browser
  ['2026-01-01T11:59:00Z', '1 minute ago'],
  ['2026-01-01T10:00:00Z', '2 hours ago'],
  ['2025-12-29T11:00:00Z', '3 days ago']
])('formats %s as %s', (iso, text) => {
  expect(formatAgo(iso, Date.parse('2026-01-01T12:00:00Z'))).toBe(text);
});
