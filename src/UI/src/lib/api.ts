import type { Device, DeviceEvent, DeviceInput, Schedule, ScheduleInput } from './types';

async function request(path: string, init?: RequestInit): Promise<Response> {
  let response: Response;
  try {
    response = await fetch(`/api/v1/${path}`, init);
  } catch {
    throw new Error('The server cannot be reached');
  }
  if (!response.ok) {
    const problem = await response.json().catch(() => null);
    throw new Error(problem?.detail ?? problem?.title ?? statusText(response.status));
  }
  return response;
}

function statusText(status: number): string {
  if (status === 429) return 'Too many requests. Please wait a minute.';
  if (status === 502 || status === 504) return 'The server cannot be reached';
  return `Request failed (${status})`;
}

const get = async <T>(path: string): Promise<T> => (await request(path)).json();

const post = (path: string, body?: unknown) =>
  request(path, {
    method: 'POST',
    ...(body === undefined ? {} : { headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) })
  });

export const api = {
  devices: () => get<Device[]>('pc-devices/'),
  addDevice: (device: DeviceInput) => post('pc-devices/add', device),
  updateDevice: (device: Device) => post(`pc-devices/${device.id}/set`, device),
  deleteDevice: (id: number) => post(`pc-devices/${id}/delete`),
  wake: (id: number) => post(`pc-devices/${id}/wake`),
  history: (id: number, limit: number, offset: number) =>
    get<DeviceEvent[]>(`pc-devices/${id}/history?limit=${limit}&offset=${offset}`),
  schedules: () => get<Schedule[]>('wake-schedules/'),
  addSchedule: (schedule: ScheduleInput) => post('wake-schedules/add', schedule),
  updateSchedule: (id: number, schedule: ScheduleInput) => post(`wake-schedules/${id}/set`, schedule),
  deleteSchedule: (id: number) => post(`wake-schedules/${id}/delete`),
  toggleSchedule: async (id: number): Promise<{ enabled: boolean }> => (await post(`wake-schedules/${id}/toggle`)).json()
};

export const errorMessage = (error: unknown) => (error instanceof Error ? error.message : String(error));
