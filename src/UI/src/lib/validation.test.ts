import { expect, it } from 'vitest';
import { validateBroadcast, validateIp, validateMac, validateName } from './validation';

it('validates names', () => {
  expect(validateName('PC')).toBeNull();
  expect(validateName('x'.repeat(64))).toBeNull();
  expect(validateName('x'.repeat(65))).not.toBeNull();
  expect(validateName('  ')).not.toBeNull();
});

it.each(['00:11:22:33:44:55', 'aA:bB:cC:dD:eE:fF', '00-11-22-33-44-55', 'aa-bb-cc-dd-ee-ff', '001122334455', 'aAbBcCdDeEfF'])(
  'accepts MAC %s', (mac) => expect(validateMac(mac)).toBeNull());

it.each(['', '00:11:22:33:44', '00:11:22:33:44:55:66', 'GG:HH:II:JJ:KK:LL', '00.11.22.33.44.55', '00:11:22:33:44:5',
  '0011223344', '00112233445566', 'AA:BB-CC:DD-EE:FF'])(
  'rejects MAC "%s"', (mac) => expect(validateMac(mac)).not.toBeNull());

it.each(['', '192.168.1.1', '10.0.0.1', '255.255.255.255', '0.0.0.0', '::1', 'fe80::1', '2001:0db8:85a3:0000:0000:8a2e:0370:7334'])(
  'accepts IP "%s"', (ip) => expect(validateIp(ip)).toBeNull());

it.each(['256.1.1.1', '192.168.1.1.1', '192.168.1', '192.168.1.1.', 'not-an-ip', '192.168.1.abc', ':::', '1::2::3'])(
  'rejects IP %s', (ip) => expect(validateIp(ip)).not.toBeNull());

it('accepts only IPv4 as broadcast address', () => {
  expect(validateBroadcast('')).toBeNull();
  expect(validateBroadcast('192.168.1.255')).toBeNull();
  expect(validateBroadcast('ff02::1')).not.toBeNull();
});
