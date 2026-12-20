<script lang="ts">
  import { api, errorMessage } from '#lib/api.ts';
  import type { Device } from '#lib/types.ts';
  import { MAX_NAME_LENGTH, validateBroadcast, validateIp, validateMac, validateName } from '#lib/validation.ts';
  import Dialog from './Dialog.svelte';

  let { device, groups, onsaved, onclose }: {
    device: Device | null;
    groups: string[];
    onsaved: (name: string) => void;
    onclose: () => void;
  } = $props();

  // A copy on purpose: live updates must not overwrite what is being typed
  // svelte-ignore state_referenced_locally
  let form = $state({
    name: device?.name ?? '',
    mac: device?.macAddress ?? '',
    ip: device?.ipAddress ?? '',
    broadcast: device?.broadcastAddress ?? '',
    group: device?.groupName ?? ''
  });
  let submitted = $state(false);
  let busy = $state(false);
  let failure = $state('');

  const errors = $derived({
    name: validateName(form.name.trim()),
    mac: validateMac(form.mac.trim()),
    ip: validateIp(form.ip.trim()),
    broadcast: validateBroadcast(form.broadcast.trim()),
    group: null
  });

  const fields = [
    { key: 'name', label: 'Name', hint: '', max: MAX_NAME_LENGTH },
    { key: 'mac', label: 'MAC address', hint: 'For example AA:BB:CC:DD:EE:FF', max: 17 },
    { key: 'ip', label: 'IP address (optional)', hint: 'Needed to see whether the device is online', max: 45 },
    { key: 'broadcast', label: 'Broadcast address (optional)', hint: '', max: 15 },
    { key: 'group', label: 'Group (optional)', hint: '', max: MAX_NAME_LENGTH }
  ] as const;

  async function save(event: SubmitEvent) {
    event.preventDefault();
    submitted = true;
    if (busy || Object.values(errors).some(Boolean)) return;

    const input = {
      name: form.name.trim(),
      macAddress: form.mac.trim(),
      ipAddress: form.ip.trim() || null,
      broadcastAddress: form.broadcast.trim() || null,
      groupName: form.group.trim() || null
    };
    busy = true;
    failure = '';
    try {
      await (device ? api.updateDevice({ ...device, ...input }) : api.addDevice(input));
      onsaved(input.name);
      onclose();
    } catch (error) {
      failure = errorMessage(error);
    } finally {
      busy = false;
    }
  }
</script>

<Dialog title={device ? 'Edit device' : 'Add device'} {onclose}>
  <form onsubmit={save} novalidate>
    {#each fields as { key, label, hint, max } (key)}
      {const error = $derived(submitted ? errors[key] : null)}
      <div class="mb-3.5">
        <label class="font-medium" for="device-{key}">{label}</label>
        <input id="device-{key}" class="field" bind:value={form[key]} maxlength={max} autocomplete="off"
          list={key === 'group' ? 'device-groups' : undefined}
          aria-invalid={!!error} aria-describedby="device-{key}-note" />
        <p id="device-{key}-note" class={['mt-1 text-sm', error ? 'text-err font-medium' : 'text-mute']}>{error ?? hint}</p>
      </div>
    {/each}
    <datalist id="device-groups">
      {#each groups as group (group)}<option value={group}></option>{/each}
    </datalist>
    {#if failure}<p class="text-err font-medium" role="alert">{failure}</p>{/if}
    <div class="mt-6 flex justify-end gap-2">
      <button type="button" class="btn-sec" onclick={onclose}>Cancel</button>
      <button class="btn-pri" disabled={busy}>Save</button>
    </div>
  </form>
</Dialog>
