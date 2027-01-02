const CACHE_TTL = 5 * 60 * 1000;

// Read only from useEffect, never in a useState initializer: the server render has no
// localStorage, so a cached value in the first client render would not match the HTML and
// React would throw the server markup away and render the page again.
export function readCachedValue(key: string): string | null {
  try {
    const cached = localStorage.getItem(key);
    if (!cached) return null;
    const { value, ts } = JSON.parse(cached) as { value: string; ts: number };
    return Date.now() - ts < CACHE_TTL ? value : null;
  } catch {
    return null;
  }
}

export function writeCachedValue(key: string, value: string): void {
  try {
    localStorage.setItem(key, JSON.stringify({ value, ts: Date.now() }));
  } catch {}
}
