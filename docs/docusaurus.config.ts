import {themes as prismThemes} from 'prism-react-renderer';
import type {Config} from '@docusaurus/types';
import type * as Preset from '@docusaurus/preset-classic';
import fs from 'node:fs';
import path from 'node:path';

// This runs in Node.js - Don't use client-side code here (browser APIs, JSX...)

async function fetchLatestNugetVersion(packageId: string, fallback: string): Promise<string> {
  try {
    const res = await fetch(`https://api.nuget.org/v3-flatcontainer/${packageId.toLowerCase()}/index.json`);
    const { versions } = await res.json() as { versions: string[] };
    // The index lists prereleases too; only show the latest stable release.
    return versions.filter(v => !v.includes('-')).at(-1) ?? fallback;
  } catch {
    return fallback;
  }
}

export type NugetPackage = { id: string; description: string };

function decodeXml(text: string): string {
  return text
    .replace(/&lt;/g, '<')
    .replace(/&gt;/g, '>')
    .replace(/&quot;/g, '"')
    .replace(/&apos;/g, "'")
    .replace(/&amp;/g, '&');
}

// The published packages, read from the projects in ../src so the docs never list them by hand:
// every project with a <PackageId> that is not <IsPackable>false</IsPackable>. The core package comes first.
function discoverPackages(corePackageId: string): NugetPackage[] {
  const srcDir = path.resolve(__dirname, '../src');
  const packages: NugetPackage[] = [];

  for (const dir of fs.readdirSync(srcDir, { withFileTypes: true })) {
    if (!dir.isDirectory()) continue;
    const projectDir = path.join(srcDir, dir.name);
    for (const file of fs.readdirSync(projectDir).filter(f => f.endsWith('.csproj'))) {
      const xml = fs.readFileSync(path.join(projectDir, file), 'utf8');
      const tag = (name: string) => xml.match(new RegExp(`<${name}>([\\s\\S]*?)</${name}>`))?.[1].trim();
      const id = tag('PackageId');
      if (!id || tag('IsPackable')?.toLowerCase() === 'false') continue;
      packages.push({ id, description: decodeXml(tag('Description') ?? '') });
    }
  }

  return packages.sort((a, b) =>
    a.id === corePackageId ? -1 : b.id === corePackageId ? 1 : a.id.localeCompare(b.id));
}

// Self-hosted fonts in static/fonts, copied from @fontsource-variable/geist{,-mono} 6.0.2 and
// @fontsource/geist-pixel 6.0.1 (OFL in static/fonts/OFL.txt).
// They are declared in an inline <style> at the top of <head> instead of in the CSS bundle, so the
// browser finds them before it has parsed the stylesheet, and the ones the first screen uses are
// preloaded. Without this the page paints in a system font and jumps when Geist arrives.
const BASE_URL = '/RResults/';

const LATIN =
  'U+20-7E, U+A0-AC, U+AE-FF, U+131, U+152-153, U+2BC, U+2C6, U+2DA, U+2DC, U+300-304, U+308-309, U+323, ' +
  'U+1EA0-1EA1, U+1EA4-1EAD, U+1EB8-1EB9, U+1EBE-1EC7, U+1ECC-1ECD, U+1ED0-1ED9, U+2013-2014, U+2018-201A, ' +
  'U+201C-201E, U+2022, U+2026, U+2032-2033, U+2039-203A, U+2044, U+20AC, U+2122, U+2191, U+2193, U+2212';
const LATIN_EXT =
  'U+100-113, U+116-12B, U+12E-130, U+132-137, U+139-13E, U+141-148, U+14A-14D, U+150-151, U+154-17E, U+18F, ' +
  'U+192, U+1A0-1A1, U+1AF-1B0, U+1CD-1CE, U+1E4-1E9, U+218-21B, U+237, U+259, U+2B9, U+2C7-2C8, U+2DD, ' +
  'U+306-30C, U+31B, U+326-328, U+1E20-1E21, U+1E80-1E85, U+1E9E, U+1EF2-1EF9, U+2020, U+20AA, U+20B1, ' +
  'U+20B4, U+20B9, U+20BD, U+A78B-A78C';
// Arrows, math and a few symbols (→ in the buttons, ≤ ≥ ≠ in the docs).
const EXTRA =
  'U+2D8-2D9, U+2DB, U+312, U+335-338, U+39B, U+3A9, U+3BB-3BC, U+3C0, U+3C9, U+E3F, U+2021, U+2028-2030, ' +
  'U+2070, U+2074-2079, U+2080-2089, U+2107, U+2117, U+2153-2155, U+215B-215E, U+2190, U+2192, U+2194-2199, ' +
  'U+219D, U+21A9-21AA, U+21B0-21B1, U+21B3-21B5, U+21E4-21E5, U+21E7, U+2202, U+2206, U+220F, U+2211, ' +
  'U+221A, U+221E, U+222B, U+2236, U+2248, U+2260, U+2264-2265, U+2326-2327, U+232B, U+23CE, U+240B-240C, ' +
  'U+2423, U+2460-2468, U+24EA, U+24FF, U+25B2-25B3, U+25B6-25B7, U+25BC-25BD, U+25C0-25C1, U+25CA-25CC, ' +
  'U+25CF, U+2639-263A, U+2776-277E, U+3003, U+301C, U+F8FF, U+FB01-FB02';

type FontFile = {
  family: string;
  file: string;
  weight: string;
  range: string;
  variable?: boolean;
  preload?: boolean;
  // 'block' for the pixel display face: the hero title waits for it (it is preloaded and small)
  // rather than flashing a fallback with completely different metrics.
  display?: 'swap' | 'block';
};

const FONTS: FontFile[] = [
  { family: 'Geist Pixel', file: 'geist-pixel-latin-400-normal.woff2', weight: '400', range: LATIN, preload: true, display: 'block' },
  { family: 'Geist Variable', file: 'geist-latin-wght-normal.woff2', weight: '100 900', range: LATIN, variable: true, preload: true },
  { family: 'Geist Variable', file: 'geist-latin-ext-wght-normal.woff2', weight: '100 900', range: LATIN_EXT, variable: true },
  { family: 'Geist Variable', file: 'geist-extra-wght-normal.woff2', weight: '100 900', range: EXTRA, variable: true },
  { family: 'Geist Mono Variable', file: 'geist-mono-latin-wght-normal.woff2', weight: '100 900', range: LATIN, variable: true, preload: true },
  { family: 'Geist Mono Variable', file: 'geist-mono-latin-ext-wght-normal.woff2', weight: '100 900', range: LATIN_EXT, variable: true },
  { family: 'Geist Mono Variable', file: 'geist-mono-extra-wght-normal.woff2', weight: '100 900', range: EXTRA, variable: true },
];

const fontUrl = (file: string) => `${BASE_URL}fonts/${file}`;

const fontFaceCss = FONTS.map(f =>
  `@font-face{font-family:'${f.family}';font-style:normal;font-display:${f.display ?? 'swap'};` +
  `font-weight:${f.weight};src:url(${fontUrl(f.file)}) format('${f.variable ? 'woff2-variations' : 'woff2'}');` +
  `unicode-range:${f.range}}`).join('');

const fontHeadTags: Config['headTags'] = [
  ...FONTS.filter(f => f.preload).map(f => ({
    tagName: 'link',
    attributes: { rel: 'preload', href: fontUrl(f.file), as: 'font', type: 'font/woff2', crossorigin: 'anonymous' },
  })),
  { tagName: 'style', attributes: {}, innerHTML: fontFaceCss },
];

export default async function createConfig(): Promise<Config> {
  // The release pipeline passes the version it just published: NuGet may not list it yet.
  const packageVersion = process.env.RRESULTS_VERSION || await fetchLatestNugetVersion('RResults', '2.0.0');
  const packages = discoverPackages('RResults');

  return {
    title: 'RResults',
    tagline: 'Rust-style Option and Result types for C#',
    favicon: 'img/icon.svg',

    future: {
      v4: true,
    },

    // GitHub Pages: https://sarcasticmoose.github.io/RResults/, deployed by .github/workflows/docs.yml
    url: 'https://sarcasticmoose.github.io',
    baseUrl: BASE_URL,
    organizationName: 'SarcasticMoose',
    projectName: 'RResults',
    // GitHub Pages serves /page and /page/ differently; fix one form so links never redirect.
    trailingSlash: false,

    headTags: fontHeadTags,

    onBrokenLinks: 'throw',
    markdown: {
      hooks: {
        onBrokenMarkdownLinks: 'warn',
      },
    },

    i18n: {
      defaultLocale: 'en',
      locales: ['en'],
    },

    presets: [
      [
        'classic',
        {
          docs: {
            sidebarPath: './sidebars.ts',
            // Versioning: https://docusaurus.io/docs/versioning
            // The newest release in versions.json is served at /docs; `docs/` is the unreleased "Next".
            // Before releasing, snapshot the docs with `bun run docusaurus docs:version X.Y.Z`.
            includeCurrentVersion: true,
            versions: {
              current: { label: 'Next', path: 'next' },
            },
          },
          blog: false,
          theme: {
            customCss: './src/css/custom.css',
          },
        } satisfies Preset.Options,
      ],
    ],

    plugins: [
      // Indexes every docs version; each hit shows the version it comes from.
      [require.resolve('docusaurus-lunr-search'), { highlightResult: true }],
    ],

    themeConfig: {
      colorMode: {
        defaultMode: 'dark',
        disableSwitch: true,
        respectPrefersColorScheme: false,
      },
      // Link previews (Open Graph / Twitter card), 1200 × 630
      image: 'img/social-card.png',
      navbar: {
        // The wordmark already carries the name, so no separate navbar title.
        logo: {
          alt: 'RResults',
          src: 'img/logo-wordmark.svg',
          height: 32,
        },
        items: [
          {
            type: 'docSidebar',
            sidebarId: 'docsSidebar',
            position: 'left',
            label: 'Docs',
          },
          {
            type: 'docsVersionDropdown',
            position: 'right',
          },
        ],
      },
      prism: {
        theme: prismThemes.github,
        // Warm theme: cream text on graphite, close to the icon colors.
        darkTheme: prismThemes.gruvboxMaterialDark,
        additionalLanguages: ['csharp', 'bash', 'json'],
      },
    } satisfies Preset.ThemeConfig,
    customFields: {
      packageVersion,
      packages,
      dotnetVersion: '11',
    },
  };
}
