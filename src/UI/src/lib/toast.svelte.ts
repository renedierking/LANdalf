interface Toast {
  id: number;
  text: string;
  error: boolean;
}

let nextId = 0;
export const toasts = $state<Toast[]>([]);

export function dismiss(id: number) {
  const index = toasts.findIndex((toast) => toast.id === id);
  if (index >= 0) toasts.splice(index, 1);
}

export function toast(text: string, error = false) {
  const id = nextId++;
  toasts.push({ id, text, error });
  setTimeout(() => dismiss(id), error ? 8000 : 4000);
}
