import fs from 'node:fs';
import path from 'node:path';

// Runs in Node.js / Bun only (reads the project files).

export type NugetPackage = { id: string; description: string; project: string };

function decodeXml(text: string): string {
  return text
    .replace(/&lt;/g, '<')
    .replace(/&gt;/g, '>')
    .replace(/&quot;/g, '"')
    .replace(/&apos;/g, "'")
    .replace(/&amp;/g, '&');
}

// The published packages, read from the projects in <repoRoot>/src so the docs never list them by hand:
// every project with a <PackageId> that is not <IsPackable>false</IsPackable>. The core package comes first.
export function discoverPackages(repoRoot: string, corePackageId: string): NugetPackage[] {
  const srcDir = path.join(repoRoot, 'src');
  const packages: NugetPackage[] = [];

  for (const dir of fs.readdirSync(srcDir, { withFileTypes: true })) {
    if (!dir.isDirectory()) continue;
    const projectDir = path.join(srcDir, dir.name);
    for (const file of fs.readdirSync(projectDir).filter(f => f.endsWith('.csproj'))) {
      const project = path.join(projectDir, file);
      const xml = fs.readFileSync(project, 'utf8');
      const tag = (name: string) => xml.match(new RegExp(`<${name}>([\\s\\S]*?)</${name}>`))?.[1].trim();
      const id = tag('PackageId');
      if (!id || tag('IsPackable')?.toLowerCase() === 'false') continue;
      packages.push({ id, description: decodeXml(tag('Description') ?? ''), project });
    }
  }

  return packages.sort((a, b) =>
    a.id === corePackageId ? -1 : b.id === corePackageId ? 1 : a.id.localeCompare(b.id));
}
