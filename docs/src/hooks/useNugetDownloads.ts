import { useEffect, useState } from 'react';
import { readCachedValue, writeCachedValue } from './cachedValue';

type SearchResponse = { data?: { id: string; totalDownloads?: number }[] };

// The two regions of NuGet search are indexed separately and either one can lag behind.
const SEARCH_URLS = [
  'https://azuresearch-usnc.nuget.org/query',
  'https://azuresearch-ussc.nuget.org/query',
];

/** Total downloads of a single package; extension packages are not added in. */
export function useNugetDownloads(packageId: string): string {
  const [downloads, setDownloads] = useState('');

  useEffect(() => {
    const cacheKey = `nuget_downloads_${packageId}`;
    const cached = readCachedValue(cacheKey);
    if (cached !== null) {
      setDownloads(cached);
      return;
    }

    const query = new URLSearchParams({
      q: `packageid:${packageId}`,
      prerelease: 'true',
      semVerLevel: '2.0.0',
    });

    const search = (url: string): Promise<SearchResponse> =>
      fetch(`${url}?${query}`).then(res => res.json());

    Promise.allSettled(SEARCH_URLS.map(search)).then(results => {
      // Download counts only grow, so the higher one is the fresher.
      const counts = results.flatMap(result =>
        result.status === 'fulfilled' ? (result.value.data ?? []).map(p => p.totalDownloads ?? 0) : [],
      );
      if (counts.length === 0) return;

      const value = formatDownloads(Math.max(...counts));
      setDownloads(value);
      writeCachedValue(cacheKey, value);
    });
  }, [packageId]);

  return downloads;
}

function formatDownloads(n: number): string {
  if (n >= 1_000_000) return `${(n / 1_000_000).toFixed(1)}M`;
  if (n >= 1_000) return `${(n / 1_000).toFixed(1)}k`;
  return String(n);
}
