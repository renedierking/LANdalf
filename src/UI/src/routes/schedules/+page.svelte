<script lang="ts">
  import { onMount } from 'svelte';
  import { api, errorMessage } from '#lib/api.ts';
  import ConfirmDialog from '#lib/components/ConfirmDialog.svelte';
  import Icon from '#lib/components/Icon.svelte';
  import ScheduleDialog from '#lib/components/ScheduleDialog.svelte';
  import { DAY_NAMES, formatDateTime, parseDays, utcToLocal, WEEK } from '#lib/time.ts';
  import { toast } from '#lib/toast.svelte.ts';
  import type { Device, Schedule } from '#lib/types.ts';

  let schedules = $state<Schedule[]>();
  let devices = $state<Device[]>([]);
  let failure = $state('');
  let dialog = $state<{ type: 'edit'; schedule: Schedule | null } | { type: 'delete'; schedule: Schedule }>();

  const entries = $derived(
    (schedules ?? [])
      .map((schedule) => ({
        schedule,
        ...utcToLocal({ time: schedule.scheduledTime, days: parseDays(schedule.daysOfWeek) })
      }))
      .sort((a, b) => a.time.localeCompare(b.time))
  );

  onMount(load);

  async function load() {
    try {
      [schedules, devices] = await Promise.all([api.schedules(), api.devices()]);
      failure = '';
    } catch (error) {
      failure = errorMessage(error);
    }
  }

  async function run(action: () => Promise<string>) {
    try {
      toast(await action());
      await load();
    } catch (error) {
      toast(errorMessage(error), true);
    }
  }

  const toggle = (schedule: Schedule) =>
    run(async () => ((await api.toggleSchedule(schedule.id)).enabled ? 'Schedule enabled' : 'Schedule disabled'));

  const remove = (schedule: Schedule) =>
    run(async () => {
      await api.deleteSchedule(schedule.id);
      return 'Schedule deleted';
    });

  const close = () => (dialog = undefined);
</script>

<svelte:head><title>Schedules - LANdalf</title></svelte:head>

<div class="my-3 flex flex-wrap items-center gap-3">
  <h1 class="flex-1 text-[32px] font-semibold">Schedules</h1>
  <button class="btn-pri" disabled={devices.length === 0} onclick={() => (dialog = { type: 'edit', schedule: null })}>Add schedule</button>
</div>

{#if failure && !schedules}
  <p class="text-err mt-8 font-medium" role="alert">{failure}</p>
  <button class="btn-sec mt-3" onclick={load}>Try again</button>
{:else if !schedules}
  <p class="text-mute mt-8">Loading schedules…</p>
{:else if devices.length === 0}
  <p class="mt-8">Add a device first, then you can schedule when it wakes up.</p>
{:else if schedules.length === 0}
  <p class="mt-8">No schedules yet. Add one to wake a device at a set time.</p>
{/if}

<div class="mt-5 grid gap-3.5 sm:grid-cols-[repeat(auto-fill,minmax(300px,1fr))]">
  {#each entries as { schedule, time, days } (schedule.id)}
    <article class="bg-card flex min-w-0 flex-col gap-3 rounded-2xl p-[18px] shadow-md">
      <div class="flex items-center">
        <p class={['flex-1 text-[46px] leading-none font-medium', !schedule.enabled && 'text-mute']}>{time}</p>
        <button role="switch" aria-checked={schedule.enabled} aria-label="Schedule for {schedule.pcDeviceName} at {time}"
          onclick={() => toggle(schedule)} class="group grid min-h-11 w-13 place-items-center rounded-full">
          <span class="bg-mute group-aria-checked:bg-pri flex h-7 w-12 items-center rounded-full px-[5px]">
            <span class="bg-card size-[18px] rounded-full motion-safe:transition-transform group-aria-checked:translate-x-5"></span>
          </span>
        </button>
      </div>
      <h2 class="text-lg leading-tight font-semibold break-words">{schedule.pcDeviceName}</h2>
      {#if days.length}
        <ul class="flex gap-1">
          {#each WEEK as day (day)}
            <li class={['grid size-[34px] place-items-center rounded-full text-[13px]',
              days.includes(day) ? 'bg-pri text-onpri font-semibold' : 'bg-soft text-mute']}>
              <span aria-hidden="true">{DAY_NAMES[day].slice(0, 2)}</span>
              <span class="sr-only">{DAY_NAMES[day]}{days.includes(day) ? '' : ' off'}</span>
            </li>
          {/each}
        </ul>
      {:else}
        <p>Once</p>
      {/if}
      <div class="mt-auto flex items-end">
        <p class="text-mute flex-1 text-sm">
          Next: {schedule.nextExecution ? formatDateTime(schedule.nextExecution) : 'not planned'}<br />
          Last: {schedule.lastExecuted ? formatDateTime(schedule.lastExecuted) : 'never'}
        </p>
        <button class="btn-icon" aria-label="Edit schedule for {schedule.pcDeviceName}" title="Edit" onclick={() => (dialog = { type: 'edit', schedule })}><Icon name="edit" /></button>
        <button class="btn-icon" aria-label="Delete schedule for {schedule.pcDeviceName}" title="Delete" onclick={() => (dialog = { type: 'delete', schedule })}><Icon name="delete" /></button>
      </div>
    </article>
  {/each}
</div>

{#if dialog?.type === 'edit'}
  <ScheduleDialog schedule={dialog.schedule} {devices} onclose={close}
    onsaved={() => {
      toast('Schedule saved');
      load();
    }} />
{:else if dialog?.type === 'delete'}
  {const schedule = $derived(dialog.schedule)}
  <ConfirmDialog title="Delete schedule?" text="{schedule.pcDeviceName} will no longer wake up at this time."
    onconfirm={() => remove(schedule)} onclose={close} />
{/if}
