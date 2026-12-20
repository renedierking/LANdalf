import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr';
import type { Device } from './types';

const delay = (attempt: number) => Math.min(1000 * 2 ** attempt, 30_000);

/**
 * Receives live status changes and keeps reconnecting until stopped.
 * onConnected also runs after every reconnect: changes may have been missed, so reload there.
 */
export function watchDevices(handlers: {
  onChange: (device: Device) => void;
  onConnected: () => void;
  onDisconnected: () => void;
}): () => void {
  let stopped = false;
  let timer: ReturnType<typeof setTimeout> | undefined;

  const connection = new HubConnectionBuilder()
    .withUrl('/hubs/devicestatus')
    .withAutomaticReconnect({ nextRetryDelayInMilliseconds: ({ previousRetryCount }) => delay(previousRetryCount) })
    .configureLogging(LogLevel.None)
    .build();

  connection.on('DeviceStatusChanged', handlers.onChange);
  connection.onreconnecting(() => !stopped && handlers.onDisconnected());
  connection.onreconnected(() => !stopped && handlers.onConnected());

  // Automatic reconnect does not cover the first connection
  async function start(attempt = 0) {
    try {
      await connection.start();
      if (!stopped) handlers.onConnected();
    } catch {
      if (stopped) return;
      handlers.onDisconnected();
      timer = setTimeout(() => start(attempt + 1), delay(attempt));
    }
  }
  start();

  return () => {
    stopped = true;
    clearTimeout(timer);
    connection.stop();
  };
}
