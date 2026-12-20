<script lang="ts">
  import type { Snippet } from 'svelte';

  // Render only while open. onclose also runs on Escape.
  let { title, onclose, children }: { title: string; onclose: () => void; children: Snippet } = $props();

  const id = $props.id();
  let dialog: HTMLDialogElement;

  $effect(() => {
    dialog.showModal();
    // Closing (not just removing) returns the focus to the button that opened the dialog
    return () => dialog?.close();
  });
</script>

<dialog bind:this={dialog} {onclose} aria-labelledby={id}
  class="bg-card text-ink m-auto max-h-[calc(100dvh-2rem)] w-[min(30rem,calc(100%-2rem))] rounded-2xl p-6 backdrop:bg-black/65">
  <h2 {id} class="mb-4 text-2xl leading-tight font-semibold break-words">{title}</h2>
  {@render children()}
</dialog>
