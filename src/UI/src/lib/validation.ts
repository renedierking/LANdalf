// Matches ValidateDevice in src/API/Handler/PcDeviceHandler.cs. Each function returns an error message or null.
export const MAX_NAME_LENGTH = 64;

const MAC = /^[0-9a-f]{2}([:-])(?:[0-9a-f]{2}\1){4}[0-9a-f]{2}$|^[0-9a-f]{12}$/i;
const OCTET = '(?:25[0-5]|2[0-4]\\d|1\\d\\d|[1-9]?\\d)';
const IPV4 = new RegExp(`^${OCTET}(?:\\.${OCTET}){3}$`);

export function validateName(value: string): string | null {
  if (!value.trim()) return 'Name is required';
  return value.length > MAX_NAME_LENGTH ? `Name must be ${MAX_NAME_LENGTH} characters or less` : null;
}

export function validateMac(value: string): string | null {
  if (!value.trim()) return 'MAC address is required';
  return MAC.test(value) ? null : 'Use XX:XX:XX:XX:XX:XX, XX-XX-XX-XX-XX-XX or XXXXXXXXXXXX';
}

export function validateIp(value: string): string | null {
  return !value || IPV4.test(value) || isIpv6(value) ? null : 'Invalid IP address';
}

/** Magic packets are sent over IPv4 only */
export function validateBroadcast(value: string): string | null {
  return !value || IPV4.test(value) ? null : 'Invalid IPv4 address';
}

function isIpv6(value: string): boolean {
  return /^[0-9a-f:.]+$/i.test(value) && value.includes(':') && URL.canParse(`http://[${value}]`);
}
