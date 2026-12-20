// Runs before first paint to avoid a flash. A separate file because the CSP forbids inline scripts.
let saved = null;
try { saved = localStorage.getItem('theme-preference'); } catch { /* storage blocked */ }
document.documentElement.dataset.theme =
  saved === 'dark' || saved === 'light' ? saved
    : matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
