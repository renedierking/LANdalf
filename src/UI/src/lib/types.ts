// Mirrors the DTOs in src/API/DTOs
export interface Device {
  id: number;
  name: string;
  macAddress: string;
  ipAddress: string | null;
  broadcastAddress: string | null;
  isOnline: boolean;
  onlineSince: string | null;
  groupName: string | null;
}

export type DeviceInput = Pick<Device, 'name' | 'macAddress' | 'ipAddress' | 'broadcastAddress' | 'groupName'>;

export interface DeviceEvent {
  id: number;
  pcDeviceId: number;
  pcDeviceName: string;
  eventType: string;
  timestamp: string;
  details: string | null;
}

export interface Schedule {
  id: number;
  pcDeviceId: number;
  pcDeviceName: string;
  /** HH:mm in UTC */
  scheduledTime: string;
  /** Comma-separated UTC weekdays, 0 = Sunday. Null: runs once. */
  daysOfWeek: string | null;
  enabled: boolean;
  lastExecuted: string | null;
  nextExecution: string | null;
  cronExpression: string;
}

export type ScheduleInput = Pick<Schedule, 'pcDeviceId' | 'scheduledTime' | 'daysOfWeek' | 'enabled'>;
