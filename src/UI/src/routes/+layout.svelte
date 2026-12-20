<script lang="ts">
  import '@fontsource-variable/outfit';
  import '@fontsource/ibm-plex-mono';
  import './layout.css';
  import type { Snippet } from 'svelte';
  import { page } from '$app/state';
  import Icon from '#lib/components/Icon.svelte';
  import { dismiss, toasts } from '#lib/toast.svelte.ts';

  let { children }: { children: Snippet } = $props();

  const links = [
    { href: '/', label: 'Devices' },
    { href: '/schedules', label: 'Schedules' }
  ];

  let theme = $state(document.documentElement.dataset.theme);

  function toggleTheme() {
    theme = theme === 'dark' ? 'light' : 'dark';
    document.documentElement.dataset.theme = theme;
    try {
      localStorage.setItem('theme-preference', theme);
    } catch {
      // Storage blocked: the choice lasts until reload
    }
  }
</script>

<div class="mx-auto flex min-h-dvh max-w-[1320px] flex-col px-4 sm:px-8">
  <header class="flex items-center gap-1 py-3">
    <a href="/" class="mr-3 text-[22px] font-semibold">LANdalf</a>
    <nav class="flex flex-1 gap-1">
      {#each links as { href, label } (href)}
        <a {href} aria-current={page.url.pathname === href ? 'page' : undefined}
          class="text-mute aria-[current=page]:bg-soft aria-[current=page]:text-ink flex min-h-11 items-center rounded-[10px] px-3">{label}</a>
      {/each}
    </nav>
    <button class="btn-icon" onclick={toggleTheme} aria-label={theme === 'dark' ? 'Light mode' : 'Dark mode'}>
      <Icon name={theme === 'dark' ? 'sun' : 'moon'} />
    </button>
  </header>

  <main class="flex-1 pb-12">{@render children()}</main>

  <footer class="text-mute flex justify-center gap-4 py-4 text-sm">
    <span>LANdalf {__APP_VERSION__ === 'dev' ? 'dev' : `v${__APP_VERSION__}`}</span>
    <a class="underline" href="https://github.com/renedierking/LANdalf" target="_blank" rel="noreferrer">GitHub</a>
  </footer>
</div>

<div class="pointer-events-none fixed inset-x-4 bottom-6 z-10 flex flex-col items-center gap-2" role="status">
  {#each toasts as { id, text, error } (id)}
    <button onclick={() => dismiss(id)} title="Dismiss"
      class={['pointer-events-auto rounded-[10px] border px-4 py-3 text-left text-white shadow-lg',
        error ? 'border-red-300 bg-red-800' : 'border-neutral-600 bg-neutral-900']}>{text}</button>
  {/each}
</div>
