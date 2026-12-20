<script lang="ts">
  import { formatAgo } from '#lib/time.ts';
  import type { Device } from '#lib/types.ts';
  import Icon from './Icon.svelte';

  let { device, waking, now, onwake, onhistory, onedit, ondelete }: {
    device: Device;
    waking: boolean;
    now: number;
    onwake: () => void;
    onhistory: () => void;
    onedit: () => void;
    ondelete: () => void;
  } = $props();

  // Without an IP address the API cannot check the device and always reports it as offline
  const status = $derived(
    device.isOnline ? `Online${device.onlineSince ? ` · ${formatAgo(device.onlineSince, now)}` : ''}`
    : device.ipAddress ? 'Offline'
    : 'Status unknown');

  const actions = $derived([
    { icon: 'history', label: 'History', run: onhistory },
    { icon: 'edit', label: 'Edit', run: onedit },
    { icon: 'delete', label: 'Delete', run: ondelete }
  ] as const);
</script>

<article class="bg-card flex min-w-0 flex-col gap-3 rounded-2xl p-2.5 shadow-md sm:w-[218px] sm:p-3.5">
  <button onclick={onwake} aria-label="Wake {device.name}"
    class={['rocker flex h-[104px] w-full flex-col items-center justify-between rounded-xl border pt-3 pb-3 font-medium sm:h-[132px] sm:pt-4',
      device.isOnline && 'on']}>
    <span class={[waking && 'motion-safe:animate-pulse']}><Icon name="power" size={30} /></span>
    <span>{device.isOnline ? 'On' : waking ? 'Waking…' : 'Wake'}</span>
  </button>
  <div>
    <h3 class="text-lg leading-tight font-semibold break-words">{device.name}</h3>
    <p class="text-mute">{status}</p>
  </div>
  <div class="text-mute font-mono text-[13px] break-words">
    {#if device.ipAddress}
      <p>{device.ipAddress}</p>
    {:else}
      <button class="text-left underline" onclick={onedit} aria-label="Add IP address: {device.name}">Add IP address</button>
    {/if}
    <p>{device.macAddress}</p>
  </div>
  <div class="mt-auto flex">
    {#each actions as { icon, label, run } (icon)}
      <button class="btn-icon max-sm:flex-1" onclick={run} aria-label="{label}: {device.name}" title={label}><Icon name={icon} /></button>
    {/each}
  </div>
</article>

<style>
  .rocker {
    background: linear-gradient(var(--soft) 50%, var(--bg) 50%);
    border-color: var(--line);
  }
  .rocker.on {
    background: linear-gradient(#ffe685 50%, #ffd644 50%);
    border-color: #d9ae00;
    color: #2b2200;
    box-shadow: 0 0 26px #ffd64466;
  }
</style>
