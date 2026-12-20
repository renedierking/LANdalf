// Up to v1.1 LANdalf was a Blazor PWA whose service worker served the app from its cache.
// Browsers that still have it fetch this file as its update: it clears that cache,
// removes itself and reloads open tabs. Keep it at this path, otherwise they stay on the old app.
self.addEventListener('install', () => self.skipWaiting());
self.addEventListener('activate', event => event.waitUntil((async () => {
  for (const key of await caches.keys()) {
    if (key.startsWith('offline-cache-')) await caches.delete(key);
  }
  await self.clients.claim();
  const tabs = await self.clients.matchAll({ type: 'window' });
  await self.registration.unregister();
  await Promise.all(tabs.map(tab => tab.navigate(tab.url)));
})()));
