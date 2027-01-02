import type { ReactNode } from 'react';
import CodeBlock from '@theme/CodeBlock';
import { useActiveVersion } from '@docusaurus/plugin-content-docs/client';
import useDocusaurusContext from '@docusaurus/useDocusaurusContext';
import type { NugetPackage } from '@site/docusaurus.config';
import { useNugetVersion } from '@site/src/hooks/useNugetVersion';

// The package list is read from ../src/*/*.csproj at build time (see docusaurus.config.ts),
// so a new package shows up here without editing the docs.
function usePackages(): { core: NugetPackage | undefined; extensions: NugetPackage[] } {
  const { siteConfig } = useDocusaurusContext();
  const [core, ...extensions] = (siteConfig.customFields?.packages as NugetPackage[] | undefined) ?? [];
  return { core, extensions };
}

// Generic type names in a package description (Option<T>, Result<T, TError>) are shown as code.
function formatDescription(description: string): ReactNode[] {
  return description
    .split(/(\w+<[^<>]+>)/)
    .map((part, i) => (i % 2 === 1 ? <code key={i}>{part}</code> : part));
}

export function PackageTable(): ReactNode {
  const { core, extensions } = usePackages();
  const packages = core ? [core, ...extensions] : extensions;

  return (
    <div className="table-scroll">
      <table>
        <thead>
          <tr>
            <th>Package</th>
            <th>What it contains</th>
          </tr>
        </thead>
        <tbody>
          {packages.map(({ id, description }) => (
            <tr key={id}>
              <td>
                <a href={`https://www.nuget.org/packages/${id}`}>
                  <code>{id}</code>
                </a>
              </td>
              <td>{formatDescription(description)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export function ExtensionInstallCommands(): ReactNode {
  const { extensions } = usePackages();

  return (
    <CodeBlock language="bash">
      {extensions.map(({ id }) => `dotnet add package ${id}`).join('\n')}
    </CodeBlock>
  );
}

// A code block whose `{version}` placeholders show an RResults version. Docs of an older release
// show that release; the newest release and Pre-release show the latest stable version: the one fetched
// at build time (customFields.packageVersion), refreshed from NuGet in the browser.
export function VersionedCodeBlock({ language, children }: { language: string; children: string }): ReactNode {
  const latest = useNugetVersion('RResults');
  const docsVersion = useActiveVersion(undefined);
  const version = docsVersion && docsVersion.name !== 'current' && !docsVersion.isLast ? docsVersion.name : latest;
  return <CodeBlock language={language}>{children.trim().replaceAll('{version}', version)}</CodeBlock>;
}
