<script lang="ts" module>
  const paths = {
    power: 'M12 3v9M6.3 6.8a8 8 0 1 0 11.4 0',
    edit: 'M4 20h4L19 9l-4-4L4 16z',
    history: 'M4 12a8 8 0 1 0 2.5-5.8L4 8.5M4 4v4.5h4.5M12 8v4l3 2',
    delete: 'M5 7h14M10 7V4h4v3M7 7l1 13h8l1-13',
    moon: 'M20 14A8 8 0 0 1 10 4a8 8 0 1 0 10 10z',
    sun: 'M8 12a4 4 0 1 0 8 0a4 4 0 1 0-8 0M12 3v2M12 19v2M3 12h2M19 12h2M5.6 5.6 7 7M17 17l1.4 1.4M18.4 5.6 17 7M7 17l-1.4 1.4'
  };
</script>

<script lang="ts">
  let { name, size = 20 }: { name: keyof typeof paths; size?: number } = $props();
</script>

<svg width={size} height={size} viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8"
  stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
  <path d={paths[name]} />
</svg>
