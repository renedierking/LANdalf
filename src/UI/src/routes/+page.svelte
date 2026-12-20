<script lang="ts">
  import { onMount } from 'svelte';
  import { SvelteSet } from 'svelte/reactivity';
  import { api, errorMessage } from '#lib/api.ts';
  import ConfirmDialog from '#lib/components/ConfirmDialog.svelte';
  import DeviceDialog from '#lib/components/DeviceDialog.svelte';
  import DeviceSwitch from '#lib/components/DeviceSwitch.svelte';
  import HistoryDialog from '#lib/components/HistoryDialog.svelte';
  import { watchDevices } from '#lib/hub.ts';
  import { toast } from '#lib/toast.svelte.ts';
  import type { Device } from '#lib/types.ts';

  const WAKING_TIMEOUT = 120_000;

  let devices = $state<Device[]>();
  let failure = $state('');
  let disconnected = $state(false);
  let query = $state('');
  let now = $state(Date.now());
  let dialog = $state<{ type: 'edit'; device: Device | null } | { type: 'history' | 'delete'; device: Device }>();
  const waking = new SvelteSet<number>();

  const groupNames = $derived([...new Set((devices ?? []).flatMap((device) => device.groupName ?? []))].sort());

  // Ungrouped devices (null) come last
  const groups = $derived.by(() => {
    const term = query.trim().toLowerCase();
    const matches = (devices ?? []).filter((device) =>
      [device.name, device.groupName, device.macAddress, device.ipAddress].some((text) => text?.toLowerCase().includes(term)));
    return [...groupNames, null]
      .map((name) => ({ name, devices: matches.filter((device) => device.groupName === name) }))
      .filter((group) => group.devices.length > 0);
  });

  onMount(() => {
    load();
    const clock = setInterval(() => (now = Date.now()), 30_000);
    const stop = watchDevices({
      onChange: (device) => {
        if (device.isOnline) waking.delete(device.id);
        now = Date.now();
        devices = devices?.map((existing) => (existing.id === device.id ? device : existing));
      },
      onConnected: () => {
        disconnected = false;
        load();
      },
      onDisconnected: () => (disconnected = true)
    });
    return () => {
      clearInterval(clock);
      stop();
    };
  });

  async function load() {
    try {
      devices = await api.devices();
      failure = '';
    } catch (error) {
      failure = errorMessage(error);
    }
  }

  async function wake(device: Device) {
    try {
      await api.wake(device.id);
      toast(`Wake-on-LAN packet sent to ${device.name}`);
      // Without an IP address the API never learns whether the device came online
      if (!device.isOnline && device.ipAddress) {
        waking.add(device.id);
        setTimeout(() => waking.delete(device.id), WAKING_TIMEOUT);
      }
    } catch (error) {
      toast(errorMessage(error), true);
    }
  }

  async function remove(device: Device) {
    try {
      await api.deleteDevice(device.id);
      toast(`${device.name} deleted`);
      await load();
    } catch (error) {
      toast(errorMessage(error), true);
    }
  }

  const close = () => (dialog = undefined);
</script>

<svelte:head><title>LANdalf</title></svelte:head>

<div class="my-3 flex flex-wrap items-center gap-3">
  <h1 class="flex-1 text-[32px] font-semibold">Devices</h1>
  <button class="btn-pri sm:order-last" onclick={() => (dialog = { type: 'edit', device: null })}>Add device</button>
  <input class="field bg-card mt-0 sm:w-64" type="search" placeholder="Search devices" aria-label="Search devices" bind:value={query} />
</div>

{#if disconnected && devices}
  <p class="border-line bg-card mt-4 rounded-[10px] border px-4 py-3" role="status">Live updates are interrupted. Reconnecting…</p>
{/if}

{#if failure && !devices}
  <p class="text-err mt-8 font-medium" role="alert">{failure}</p>
  <button class="btn-sec mt-3" onclick={load}>Try again</button>
{:else if !devices}
  <p class="text-mute mt-8">Loading devices…</p>
{:else if devices.length === 0}
  <p class="mt-8">No devices yet. Add your first device to wake it from here.</p>
{:else if groups.length === 0}
  <p class="mt-8">No device matches “{query}”.</p>
{/if}

<div class="flex flex-wrap gap-x-9">
  {#each groups as group (group.name)}
    <section class="max-sm:w-full">
      <h2 class="mt-7 mb-3 text-xl font-semibold break-words">{group.name ?? 'Ungrouped'}</h2>
      <div class="grid grid-cols-2 gap-3.5 sm:flex sm:flex-wrap">
        {#each group.devices as device (device.id)}
          <DeviceSwitch {device} {now} waking={waking.has(device.id)}
            onwake={() => wake(device)}
            onhistory={() => (dialog = { type: 'history', device })}
            onedit={() => (dialog = { type: 'edit', device })}
            ondelete={() => (dialog = { type: 'delete', device })} />
        {/each}
      </div>
    </section>
  {/each}
</div>

{#if dialog?.type === 'edit'}
  <DeviceDialog device={dialog.device} groups={groupNames} onclose={close}
    onsaved={(name) => {
      toast(`${name} saved`);
      load();
    }} />
{:else if dialog?.type === 'history'}
  <HistoryDialog device={dialog.device} onclose={close} />
{:else if dialog?.type === 'delete'}
  {const device = $derived(dialog.device)}
  <ConfirmDialog title="Delete {device.name}?" text="Its history and schedules are deleted too."
    onconfirm={() => remove(device)} onclose={close} />
{/if}
