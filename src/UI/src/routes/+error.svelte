<script lang="ts">
  import { page } from '$app/state';
</script>

<svelte:head><title>{page.status} - LANdalf</title></svelte:head>

<h1 class="mt-10 text-[32px] leading-tight font-semibold">{page.status === 404 ? 'This page does not exist' : 'Something went wrong'}</h1>
<a class="btn-pri mt-6" href="/">Back to devices</a>
