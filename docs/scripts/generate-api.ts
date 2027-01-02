// Generates the API reference (docs/api) from the XML doc comments of the published packages.
//
//   bun scripts/generate-api.ts [--src <repo checkout>] [--out <dir>]
//
// Each package in <src>/src is built with its XML documentation file, xmldocmd turns the assembly
// and the XML into Markdown, and the pages are rearranged for the Docusaurus sidebar: one folder
// per package, one per namespace and one per type, whose page becomes the folder's index.
// --src defaults to this repository; pass another checkout (e.g. a worktree of an older tag) to
// generate the reference for a released version before snapshotting it with docs:version:api.

import { spawnSync } from 'node:child_process';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { discoverPackages, type NugetPackage } from './packages';

const docsDir = path.resolve(__dirname, '..');
const repoRoot = path.resolve(docsDir, '..');

function option(name: string, fallback: string): string {
  const i = process.argv.indexOf(name);
  return i >= 0 && process.argv[i + 1] ? path.resolve(process.argv[i + 1]) : fallback;
}

const srcRoot = option('--src', repoRoot);
const outDir = option('--out', path.join(docsDir, 'api'));

function run(command: string, args: string[], cwd: string, env: NodeJS.ProcessEnv = process.env): void {
  const result = spawnSync(command, args, { cwd, env, stdio: 'inherit' });
  if (result.status !== 0) {
    throw new Error(`${command} ${args.join(' ')} failed with exit code ${result.status}`);
  }
}

// xmldocmd loads the assembly with LoadFrom, which finds dependencies next to it but not in shared
// frameworks other than Microsoft.NETCore.App. Copy the ones the project references (ASP.NET Core)
// from the newest installed runtime into the build output.
function copySharedFrameworks(project: string, binDir: string): void {
  const frameworks = [...fs.readFileSync(project, 'utf8').matchAll(/<FrameworkReference\s+Include="([^"]+)"/g)].map(m => m[1]);
  if (frameworks.length === 0) return;

  const runtimes = spawnSync('dotnet', ['--list-runtimes'], { encoding: 'utf8' }).stdout
    .split('\n')
    .map(line => line.match(/^(\S+) (\S+) \[(.+)\]$/))
    .filter((m): m is RegExpMatchArray => m !== null);

  const newer = (a: string, b: string) => a.localeCompare(b, undefined, { numeric: true }) > 0;
  for (const framework of frameworks) {
    let best: RegExpMatchArray | undefined;
    for (const r of runtimes) if (r[1] === framework && (!best || newer(r[2], best[2]))) best = r;
    if (!best) throw new Error(`Shared framework ${framework} is not installed`);

    const dir = path.join(best[3], best[2]);
    for (const dll of fs.readdirSync(dir).filter(f => f.endsWith('.dll'))) {
      const target = path.join(binDir, dll);
      if (!fs.existsSync(target)) fs.copyFileSync(path.join(dir, dll), target);
    }
  }
}

// ---- Layout ---------------------------------------------------------------------------------

const slug = (name: string) => name.toLowerCase().replace(/\./g, '-');
// GitHub Pages reads a dot in the last URL segment as a file extension, so no page name keeps one.
const pageName = (name: string) => name.replace(/\./g, '-');

// "Result<T,TError>" -> "Result<T, TError>"
const display = (text: string) => decode(text).replace(/,(?=\S)/g, ', ');

function decode(text: string): string {
  return text.replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&amp;/g, '&');
}

const KINDS = /\s+(assembly|namespace|class|structure|interface|enumeration|delegate|constructor|method|property|field|event|operator)$/;

type Page = { from: string; to: string; label?: string };
type Plan = { pages: Page[]; namespaces: Map<string, string> };

/** Maps every file xmldocmd wrote (relative to rawDir) to its place under the package folder. */
function planPages(rawDir: string, pkg: NugetPackage, assembly: string): Plan {
  const pages: Page[] = [];
  const namespaces = new Map<string, string>();
  const nsFolder = (ns: string) => {
    const rest = ns.startsWith(`${assembly}.`) ? ns.slice(assembly.length + 1) : ns === assembly ? '' : ns;
    return rest === '' ? '' : slug(rest);
  };

  pages.push({ from: `${assembly}.md`, to: 'index.md', label: pkg.id });

  for (const entry of fs.readdirSync(rawDir, { withFileTypes: true })) {
    if (!entry.isDirectory()) continue;
    const ns = entry.name;
    const nsDir = path.join(rawDir, ns);
    const files = fs.readdirSync(nsDir, { withFileTypes: true });
    if (nsFolder(ns) !== '') namespaces.set(nsFolder(ns), ns);

    for (const file of files.filter(f => f.isFile() && f.name.endsWith('.md'))) {
      const type = file.name.slice(0, -3);
      const typeDir = path.posix.join(nsFolder(ns), pageName(type));
      pages.push({ from: path.posix.join(ns, file.name), to: path.posix.join(typeDir, 'index.md') });

      const membersDir = path.join(nsDir, type);
      if (!fs.existsSync(membersDir)) continue;
      // xmldocmd names the constructor page after the type ("BaseError.md" in "BaseError/"), which
      // Docusaurus would also take for the folder's index.
      const typeName = type.split('.').pop()!.replace(/-\d+$/, '');
      for (const member of fs.readdirSync(membersDir).filter(f => f.endsWith('.md'))) {
        const name = member.slice(0, -3);
        pages.push({
          from: path.posix.join(ns, type, member),
          to: path.posix.join(typeDir, `${name === typeName ? 'constructor' : pageName(name)}.md`),
        });
      }
    }
  }

  return { pages, namespaces };
}

// ---- Rewriting ------------------------------------------------------------------------------

function frontMatter(fields: Record<string, string | number | undefined>): string {
  const lines = Object.entries(fields)
    .filter(([, value]) => value !== undefined)
    .map(([key, value]) => `${key}: ${typeof value === 'number' ? value : JSON.stringify(value)}`);
  return `---\n${lines.join('\n')}\n---\n\n`;
}

/** The sidebar label for a page, from its "# Title kind" heading. */
function labelFor(heading: string, isTypePage: boolean): string {
  const kind = heading.match(KINDS)?.[1];
  const name = display(heading.replace(KINDS, ''));
  if (isTypePage) return name;
  if (kind === 'constructor') return 'Constructor';
  if (kind === 'operator') return `${name.split(' ').pop()} operator`;
  // "Type<T>.Member<U>": the member is what follows the last dot outside angle brackets.
  let depth = 0;
  for (let i = name.length - 1; i >= 0; i--) {
    if (name[i] === '>') depth++;
    else if (name[i] === '<') depth--;
    else if (name[i] === '.' && depth === 0) return name.slice(i + 1);
  }
  return name;
}

function rewriteLinks(content: string, fromRel: string, toRel: string, moved: Map<string, string>): string {
  return content.replace(/\]\(([^)\s]+?\.md)(#[^)]*)?\)/g, (match, target: string, anchor = '') => {
    if (/^[a-z]+:/i.test(target)) return match;
    const oldTarget = path.posix.normalize(path.posix.join(path.posix.dirname(fromRel), target.replace(/\.md\.md$/, '.md')));
    const newTarget = moved.get(oldTarget);
    if (!newTarget) return match;
    let relative = path.posix.relative(path.posix.dirname(toRel), newTarget);
    if (!relative.startsWith('.')) relative = `./${relative}`;
    return `](${relative}${anchor})`;
  });
}

function writePackage(rawDir: string, packageDir: string, pkg: NugetPackage, assembly: string, position: number): void {
  const { pages, namespaces } = planPages(rawDir, pkg, assembly);
  const moved = new Map(pages.map(p => [p.from, p.to]));
  const categories = new Map<string, { label: string; position?: number }>();

  for (const page of pages) {
    const source = fs.readFileSync(path.join(rawDir, page.from), 'utf8');
    // Overloads share a page, whose first heading ends in "(1 of N)".
    const heading = (source.match(/^# (.+)$/m)?.[1] ?? pkg.id).replace(/ \(\d+ of \d+\)$/, '');
    const isTypePage = page.to.endsWith('/index.md') && page.from.split('/').length === 2;
    const label = page.label ?? labelFor(heading, isTypePage);

    const body = rewriteLinks(source, page.from, page.to, moved)
      .replace(/^<!-- DO NOT EDIT: generated by xmldocmd.*-->\s*$/m, '')
      .trimEnd();

    const target = path.join(packageDir, page.to);
    fs.mkdirSync(path.dirname(target), { recursive: true });
    fs.writeFileSync(target, frontMatter({ title: display(heading), sidebar_label: label }) + body + '\n');

    const dir = path.posix.dirname(page.to);
    if (isTypePage) categories.set(dir, { label });
  }

  // Namespace folders are labelled with the full namespace.
  for (const [dir, ns] of namespaces) categories.set(dir, { label: ns });

  fs.mkdirSync(packageDir, { recursive: true });
  categories.set('.', { label: pkg.id, position });
  for (const [dir, { label, position: pos }] of categories) {
    const file = path.join(packageDir, dir, '_category_.json');
    fs.writeFileSync(file, JSON.stringify({ label, collapsed: true, ...(pos ? { position: pos } : {}) }, null, 2) + '\n');
  }
}

function writeOverview(packages: NugetPackage[], folders: string[]): void {
  const list = packages
    .map((pkg, i) => `- [${pkg.id}](./${folders[i]}/index.md): ${pkg.description}`)
    .join('\n');

  const content =
    frontMatter({ title: 'API reference', sidebar_label: 'Overview', sidebar_position: 0, slug: '/' }) +
    `# API reference\n\n` +
    `Every public type and member of the packages, generated from their XML doc comments. ` +
    `For guides and examples, see the [docs](/docs/installation).\n\n` +
    `${list}\n`;

  fs.writeFileSync(path.join(outDir, 'index.md'), content);
}

// ---- Main -----------------------------------------------------------------------------------

const packages = discoverPackages(srcRoot, 'RResults');
const work = fs.mkdtempSync(path.join(os.tmpdir(), 'rresults-api-'));

try {
  run('dotnet', ['tool', 'restore'], repoRoot);
  fs.rmSync(outDir, { recursive: true, force: true });
  fs.mkdirSync(outDir, { recursive: true });

  const folders: string[] = [];
  packages.forEach((pkg, i) => {
    const assembly = path.basename(pkg.project, '.csproj');
    const binDir = path.join(work, 'bin', assembly);
    const rawDir = path.join(work, 'md', assembly);

    // Restore on its own: global properties passed to `dotnet build` also reach its implicit restore,
    // which then failed on CI (MSB4181, "RestoreTask returned false but did not log an error").
    run('dotnet', ['restore', pkg.project, '--nologo', '-v', 'minimal'], srcRoot);
    run('dotnet', [
      'build', pkg.project, '--no-restore', '-c', 'Release', '-o', binDir, '--nologo', '-v', 'minimal',
      // Older tags don't set it in their projects; the reference needs the XML file either way.
      '-p:GenerateDocumentationFile=true',
    ], srcRoot);

    copySharedFrameworks(pkg.project, binDir);

    // xmldocmd targets an older runtime; it must run on the newest one to load net11.0 assemblies.
    run('dotnet', ['tool', 'run', 'xmldocmd', path.join(binDir, `${assembly}.dll`), rawDir, '--skip-unbrowsable', '--quiet'],
      repoRoot, { ...process.env, DOTNET_ROLL_FORWARD: 'LatestMajor' });

    const folder = slug(pkg.id);
    writePackage(rawDir, path.join(outDir, folder), pkg, assembly, i + 1);
    folders.push(folder);
  });

  writeOverview(packages, folders);
  console.log(`API reference for ${packages.map(p => p.id).join(', ')} written to ${path.relative(process.cwd(), outDir) || '.'}`);
} finally {
  fs.rmSync(work, { recursive: true, force: true });
}
