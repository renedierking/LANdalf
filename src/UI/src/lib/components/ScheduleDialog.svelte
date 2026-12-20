<script lang="ts">
  import { api, errorMessage } from '#lib/api.ts';
  import { DAY_NAMES, localToUtc, parseDays, utcToLocal, WEEK } from '#lib/time.ts';
  import type { Device, Schedule } from '#lib/types.ts';
  import Dialog from './Dialog.svelte';

  let { schedule, devices, onsaved, onclose }: {
    schedule: Schedule | null;
    devices: Device[];
    onsaved: () => void;
    onclose: () => void;
  } = $props();

  // svelte-ignore state_referenced_locally
  const initial = schedule
    ? utcToLocal({ time: schedule.scheduledTime, days: parseDays(schedule.daysOfWeek) })
    : { time: '08:00', days: [] };
  // svelte-ignore state_referenced_locally
  let form = $state({
    deviceId: schedule?.pcDeviceId ?? devices[0].id,
    time: initial.time,
    recurring: initial.days.length > 0,
    days: initial.days,
    enabled: schedule?.enabled ?? true
  });
  let busy = $state(false);
  let failure = $state('');

  async function save(event: SubmitEvent) {
    event.preventDefault();
    if (busy) return;
    if (!form.time) {
      failure = 'Please select a time';
      return;
    }
    if (form.recurring && form.days.length === 0) {
      failure = 'Please select at least one day';
      return;
    }

    const utc = localToUtc({ time: form.time, days: form.recurring ? form.days : [] });
    const input = {
      pcDeviceId: form.deviceId,
      scheduledTime: utc.time,
      daysOfWeek: utc.days.join(',') || null,
      enabled: form.enabled
    };
    busy = true;
    failure = '';
    try {
      await (schedule ? api.updateSchedule(schedule.id, input) : api.addSchedule(input));
      onsaved();
      onclose();
    } catch (error) {
      failure = errorMessage(error);
    } finally {
      busy = false;
    }
  }
</script>

<Dialog title={schedule ? 'Edit schedule' : 'Add schedule'} {onclose}>
  <form onsubmit={save} novalidate class="space-y-4">
    <label class="block font-medium">Device
      <select class="field" bind:value={form.deviceId} disabled={!!schedule}>
        {#each devices as device (device.id)}<option value={device.id}>{device.name}</option>{/each}
      </select>
    </label>
    <label class="block font-medium">Wake time (your local time)
      <input class="field" type="time" bind:value={form.time} />
    </label>
    <fieldset>
      <legend class="font-medium">Repeat</legend>
      <div class="flex flex-wrap gap-x-6">
        <label class="flex min-h-11 items-center gap-2"><input type="radio" class="accent-pri size-5" bind:group={form.recurring} value={false} /> Once</label>
        <label class="flex min-h-11 items-center gap-2"><input type="radio" class="accent-pri size-5" bind:group={form.recurring} value={true} /> On selected days</label>
      </div>
    </fieldset>
    {#if form.recurring}
      <fieldset class="flex flex-wrap gap-1.5">
        <legend class="sr-only">Days</legend>
        {#each WEEK as day (day)}
          <label class="bg-soft has-checked:bg-pri has-checked:text-onpri has-focus-visible:outline-3 relative flex h-11 w-12 cursor-pointer items-center justify-center rounded-[10px]">
            <input type="checkbox" class="sr-only" bind:group={form.days} value={day} />{DAY_NAMES[day]}
          </label>
        {/each}
      </fieldset>
    {/if}
    <label class="flex min-h-11 items-center gap-2"><input type="checkbox" class="accent-pri size-5" bind:checked={form.enabled} /> Enabled</label>
    {#if failure}<p class="text-err font-medium" role="alert">{failure}</p>{/if}
    <div class="flex justify-end gap-2">
      <button type="button" class="btn-sec" onclick={onclose}>Cancel</button>
      <button class="btn-pri" disabled={busy}>Save</button>
    </div>
  </form>
</Dialog>
