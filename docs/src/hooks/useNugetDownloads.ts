import { useEffect, useState } from 'react';
import { readCachedValue, writeCachedValue } from './cachedValue';

type SearchResponse = { data?: { id: string; totalDownloads?: number }[] };

/**
 * Total downloads of a package family: the package `prefix` itself plus every `prefix.*` package
 * (e.g. RResults, RResults.Extensions.Functional, RResults.Extensions.AspNetCore), summed the way
 * nuget.org adds them up for an owner.
 */
export function useNugetDownloads(prefix: string): string {
  const [downloads, setDownloads] = useState('');

  useEffect(() => {
    const cacheKey = `nuget_downloads_family_${prefix}`;
    const cached = readCachedValue(cacheKey);
    if (cached !== null) {
      setDownloads(cached);
      return;
    }

    const query = new URLSearchParams({
      q: prefix,
      prerelease: 'true',
      semVerLevel: '2.0.0',
      take: '100',
    });

    fetch(`https://azuresearch-usnc.nuget.org/query?${query}`)
      .then(res => res.json())
      .then(({ data }: SearchResponse) => {
        const lower = prefix.toLowerCase();
        const family = (data ?? []).filter(p => {
          const id = p.id.toLowerCase();
          return id === lower || id.startsWith(`${lower}.`);
        });
        if (family.length === 0) return;

        const total = family.reduce((sum, p) => sum + (p.totalDownloads ?? 0), 0);
        const value = formatDownloads(total);
        setDownloads(value);
        writeCachedValue(cacheKey, value);
      })
      .catch(() => {});
  }, [prefix]);

  return downloads;
}

function formatDownloads(n: number): string {
  if (n >= 1_000_000) return `${(n / 1_000_000).toFixed(1)}M`;
  if (n >= 1_000) return `${(n / 1_000).toFixed(1)}k`;
  return String(n);
}
