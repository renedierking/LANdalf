<script lang="ts">
  import { onMount } from 'svelte';
  import { api, errorMessage } from '#lib/api.ts';
  import { formatDateTime } from '#lib/time.ts';
  import type { Device, DeviceEvent } from '#lib/types.ts';
  import Dialog from './Dialog.svelte';

  let { device, onclose }: { device: Device; onclose: () => void } = $props();

  const PAGE_SIZE = 20;
  const labels: Record<string, string> = {
    WakeCommandSent: 'Wake command sent',
    CameOnline: 'Came online',
    WentOffline: 'Went offline'
  };

  let events = $state<DeviceEvent[]>([]);
  let loading = $state(true);
  let hasMore = $state(false);
  let failure = $state('');

  onMount(load);

  async function load() {
    loading = true;
    failure = '';
    try {
      const page = await api.history(device.id, PAGE_SIZE, events.length);
      // New events shift the pages, so the next page can repeat known entries
      const known = new Set(events.map((event) => event.id));
      events.push(...page.filter((event) => !known.has(event.id)));
      hasMore = page.length === PAGE_SIZE;
    } catch (error) {
      failure = errorMessage(error);
    } finally {
      loading = false;
    }
  }
</script>

<Dialog title="History of {device.name}" {onclose}>
  <ul>
    {#each events as event (event.id)}
      <li class="border-line flex flex-wrap justify-between gap-x-4 border-t py-2.5">
        <span>{labels[event.eventType] ?? event.eventType}</span>
        <time class="text-mute" datetime={event.timestamp}>{formatDateTime(event.timestamp)}</time>
        {#if event.details}<span class="text-mute w-full text-sm break-words">{event.details}</span>{/if}
      </li>
    {/each}
  </ul>
  {#if loading}
    <p class="text-mute">Loading…</p>
  {:else if failure}
    <p class="text-err font-medium" role="alert">{failure}</p>
    <button class="btn-sec mt-2" onclick={load}>Try again</button>
  {:else if events.length === 0}
    <p class="text-mute">No events recorded yet.</p>
  {:else if hasMore}
    <button class="btn-sec mt-2 w-full" onclick={load}>Load more</button>
  {/if}
  <div class="mt-6 flex justify-end">
    <button class="btn-sec" onclick={onclose}>Close</button>
  </div>
</Dialog>
