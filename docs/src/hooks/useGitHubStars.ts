import { useEffect, useState } from 'react';
import { readCachedValue, writeCachedValue } from './cachedValue';

export function useGitHubStars(repo: string): string {
  const [stars, setStars] = useState('');

  useEffect(() => {
    const cacheKey = `github_stars_${repo}`;
    const cached = readCachedValue(cacheKey);
    if (cached !== null) {
      setStars(cached);
      return;
    }

    fetch(`https://api.github.com/repos/${repo}`)
      .then(res => res.json())
      .then((data: { stargazers_count?: number }) => {
        if (data.stargazers_count !== undefined) {
          const value = String(data.stargazers_count);
          setStars(value);
          writeCachedValue(cacheKey, value);
        }
      })
      .catch(() => {});
  }, [repo]);

  return stars;
}
