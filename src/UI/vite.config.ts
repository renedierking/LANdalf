import adapter from '@sveltejs/adapter-static';
import { sveltekit } from '@sveltejs/kit/vite';
import tailwindcss from '@tailwindcss/vite';
import { defineConfig } from 'vitest/config';

const api = { target: 'http://localhost:5215', ws: true };

export default defineConfig({
  plugins: [
    tailwindcss(),
    sveltekit({
      adapter: adapter({ fallback: 'index.html' }),
      csp: {
        mode: 'hash',
        directives: {
          'default-src': ['self'],
          'style-src': ['self', 'unsafe-inline'],
          'object-src': ['none'],
          'base-uri': ['self'],
          'form-action': ['self']
        }
      }
    })
  ],
  define: { __APP_VERSION__: JSON.stringify(process.env.VERSION || 'dev') },
  server: { proxy: { '/api': api, '/hubs': api } },
  test: { include: ['src/**/*.test.ts'], env: { TZ: 'Europe/Berlin' } }
});
