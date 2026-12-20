<script lang="ts">
  import Dialog from './Dialog.svelte';

  let { title, text, onconfirm, onclose }: {
    title: string;
    text: string;
    onconfirm: () => Promise<void>;
    onclose: () => void;
  } = $props();

  let busy = $state(false);

  async function confirm() {
    busy = true;
    await onconfirm();
    onclose();
  }
</script>

<Dialog {title} {onclose}>
  <p>{text}</p>
  <div class="mt-6 flex justify-end gap-2">
    <button class="btn-sec" onclick={onclose}>Cancel</button>
    <button class="btn-pri" disabled={busy} onclick={confirm}>Delete</button>
  </div>
</Dialog>
