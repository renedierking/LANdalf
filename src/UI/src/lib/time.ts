export const DAY_NAMES = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];
/** Display order, Monday first */
export const WEEK = [1, 2, 3, 4, 5, 6, 0];

export interface WeeklyTime {
  /** HH:mm */
  time: string;
  /** 0 = Sunday. Empty: runs once. */
  days: number[];
}

const hhmm = (hours: number, minutes: number) =>
  `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}`;

const shiftDays = (days: number[], shift: number) => days.map((day) => (day + shift + 7) % 7).sort();

// The API stores UTC. Near midnight the UTC weekday differs from the local one, so the days move along.
// Uses today's UTC offset: the API knows no time zone, so schedules shift by an hour when DST changes.
export function localToUtc({ time, days }: WeeklyTime): WeeklyTime {
  const [hours, minutes] = time.split(':').map(Number);
  const date = new Date();
  date.setHours(hours, minutes, 0, 0);
  return {
    time: hhmm(date.getUTCHours(), date.getUTCMinutes()),
    days: shiftDays(days, date.getUTCDay() - date.getDay())
  };
}

export function utcToLocal({ time, days }: WeeklyTime): WeeklyTime {
  const [hours, minutes] = time.split(':').map(Number);
  const date = new Date();
  date.setUTCHours(hours, minutes, 0, 0);
  return {
    time: hhmm(date.getHours(), date.getMinutes()),
    days: shiftDays(days, date.getDay() - date.getUTCDay())
  };
}

export const parseDays = (days: string | null) =>
  (days ?? '').split(',').filter((day) => day.trim()).map(Number);

const ago = (count: number, unit: string) => `${count} ${unit}${count === 1 ? '' : 's'} ago`;

export function formatAgo(iso: string, now = Date.now()): string {
  const minutes = Math.floor((now - Date.parse(iso)) / 60_000);
  if (minutes < 1) return 'just now';
  if (minutes < 60) return ago(minutes, 'minute');
  if (minutes < 24 * 60) return ago(Math.floor(minutes / 60), 'hour');
  return ago(Math.floor(minutes / (24 * 60)), 'day');
}

const dateTime = new Intl.DateTimeFormat('en-GB', {
  weekday: 'short', day: 'numeric', month: 'short', hour: '2-digit', minute: '2-digit'
});
export const formatDateTime = (iso: string) => dateTime.format(new Date(iso));
