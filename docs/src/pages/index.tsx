import { useState, type CSSProperties, type ReactNode } from 'react';
import clsx from 'clsx';
import Link from '@docusaurus/Link';
import { useDocsPreferredVersion } from '@docusaurus/plugin-content-docs/client';
import useDocusaurusContext from '@docusaurus/useDocusaurusContext';
import Layout from '@theme/Layout';
import Heading from '@theme/Heading';
import CodeBlock from '@theme/CodeBlock';
import { useNugetVersion } from '@site/src/hooks/useNugetVersion';
import { useNugetDownloads } from '@site/src/hooks/useNugetDownloads';
import { useGitHubStars } from '@site/src/hooks/useGitHubStars';

import styles from './index.module.css';

const REPO = 'SarcasticMoose/RResults';

const PACKAGES = [
  { id: 'RResults', description: 'Option<T>, Result<T, TError>, errors and analyzers' },
  { id: 'RResults.Extensions.Functional', description: 'Map, AndThen, UnwrapOr and friends, sync and async' },
  { id: 'RResults.Extensions.AspNetCore', description: 'Typed HTTP results and RFC 9457 problem details' },
];

const PRESETS = ['30', '500', '-5', 'abc'];

const BALANCE = 100;

type WithdrawError = 'NotANumber' | 'NotPositive' | 'InsufficientFunds';
type Outcome = { value: number } | { error: WithdrawError };

// Same rules as int.TryParse with the default NumberStyles.Integer:
// optional surrounding whitespace, optional sign, digits, within the Int32 range.
function tryParseInt(input: string): number | null {
  if (!/^\s*[+-]?\d+\s*$/.test(input)) return null;
  const value = Number(input.trim());
  return value >= -2147483648 && value <= 2147483647 ? value : null;
}

// Mirrors the chain shown in the demo: every step runs only if the previous one returned Ok.
function withdraw(input: string): Outcome[] {
  const amount = tryParseInt(input);
  if (amount === null) return [{ error: 'NotANumber' }];
  if (amount <= 0) return [{ value: amount }, { error: 'NotPositive' }];
  const last: Outcome = amount <= BALANCE ? { value: BALANCE - amount } : { error: 'InsufficientFunds' };
  return [{ value: amount }, { value: amount }, last];
}

function useCopy(text: string) {
  const [copied, setCopied] = useState(false);

  const markCopied = () => {
    setCopied(true);
    setTimeout(() => setCopied(false), 1500);
  };

  // navigator.clipboard exists only in secure contexts (https, localhost),
  // so fall back to a hidden textarea when the site is served over plain http.
  const fallbackCopy = () => {
    const textarea = document.createElement('textarea');
    textarea.value = text;
    textarea.setAttribute('readonly', '');
    textarea.style.position = 'fixed';
    textarea.style.opacity = '0';
    document.body.appendChild(textarea);
    textarea.select();
    const ok = document.execCommand('copy');
    document.body.removeChild(textarea);
    if (ok) markCopied();
  };

  const copy = () => {
    if (navigator.clipboard && window.isSecureContext) {
      navigator.clipboard.writeText(text).then(markCopied, fallbackCopy);
    } else {
      fallbackCopy();
    }
  };

  return { copied, copy };
}

const TITLE_LINES = ['Stop throwing.', 'Start returning.'];

// Types the title out one character at a time. Pure CSS: every character is in the
// markup from the start (hidden, so nothing shifts) and gets its own animation delay.
// Words stay in nowrap spans so a line can still wrap, but only between words.
function TypedTitle() {
  let index = 0;
  const last = TITLE_LINES.join('').length - 1;

  return (
    <Heading as="h1" className={styles.title}>
      <span className={styles.srOnly}>{TITLE_LINES.join(' ')}</span>
      <span aria-hidden>
        {TITLE_LINES.map((line, l) => (
          <span key={line} className={clsx(styles.titleLine, l === 1 && styles.titleAccent)}>
            {line.split(/(\s+)/).map((word, w) => (
              <span key={w} className={styles.titleWord}>
                {[...word].map((ch) => {
                  const i = index++;
                  return (
                    <span
                      key={i}
                      className={clsx(styles.ch, i === last && styles.chLast)}
                      style={{ '--i': i } as CSSProperties}>
                      {ch}
                    </span>
                  );
                })}
              </span>
            ))}
          </span>
        ))}
      </span>
    </Heading>
  );
}

function Intro() {
  return (
    <div className={styles.intro}>
      <div>
        <TypedTitle />
      </div>

      <div className={clsx(styles.introSide, styles.reveal)}>
        <p className={styles.lead}>
          Rust's <code>Option&lt;T&gt;</code> and <code>Result&lt;T, TError&gt;</code> for C#, built on
          C# 15 unions. A method returns its error instead of throwing it, so the caller sees the failure in the
          signature. Pattern matching doesn't allocate, and the library works with Native AOT.
        </p>
        <div className={styles.actions}>
          <Link className={clsx(styles.btn, styles.btnPrimary)} to="/docs/installation">
            Get started <span aria-hidden>→</span>
          </Link>
          <Link className={clsx(styles.btn, styles.btnGhost)} href={`https://github.com/${REPO}`}>
            GitHub
          </Link>
          <Link className={clsx(styles.btn, styles.btnGhost)} href="https://www.nuget.org/packages/RResults">
            NuGet
          </Link>
        </div>
      </div>
    </div>
  );
}

// The program the console below runs.
const PROGRAM = `var result = Parse(Console.ReadLine())
    .AndThen(EnsurePositive)
    .AndThen(amount => Withdraw(${BALANCE}, amount));

Console.WriteLine(result switch
{
    Ok<int>(var left) => $"{left} left",
    Err<WithdrawError>(var error) => $"denied: {error}",
});

Result<int, WithdrawError> Parse(string? text) =>
    int.TryParse(text, out var amount)
        ? new Ok<int>(amount)
        : new Err<WithdrawError>(WithdrawError.NotANumber);

Result<int, WithdrawError> EnsurePositive(int amount) =>
    amount > 0
        ? new Ok<int>(amount)
        : new Err<WithdrawError>(WithdrawError.NotPositive);

Result<int, WithdrawError> Withdraw(int balance, int amount) =>
    amount <= balance
        ? new Ok<int>(balance - amount)
        : new Err<WithdrawError>(WithdrawError.InsufficientFunds);`;

// Line numbers of the two switch arms in PROGRAM, to highlight the one that runs.
const OK_LINE = 7;
const ERR_LINE = 8;

// One call of the chain and what it returned. No outcome means an earlier call failed and this one never ran.
function TraceLine({ call, outcome }: { call: string; outcome?: Outcome }) {
  return (
    <li className={clsx(styles.traceLine, !outcome && styles.traceSkipped)}>
      <span>{call}</span>
      {!outcome ? (
        <span>skipped</span>
      ) : 'error' in outcome ? (
        <span className={styles.traceErr}>Err({outcome.error})</span>
      ) : (
        <span className={styles.traceOk}>Ok({outcome.value})</span>
      )}
    </li>
  );
}

// The program with its console beside it: the typed amount goes through the chain one call at a time.
function ResultBox() {
  const [input, setInput] = useState('30');
  const steps = withdraw(input);
  const result = steps[steps.length - 1];
  const amount = tryParseInt(input) ?? 'amount';

  return (
    <section aria-labelledby="try-result">
      <h2 id="try-result" className={styles.demoTitle}>
        <span className={styles.sectionMark}>&gt;</span> try it
      </h2>
      <p className={styles.demoHint}>
        Withdraw from a balance of {BALANCE}. The first step that fails skips the rest, with no <code>try</code>/
        <code>catch</code>.
      </p>
      <div className={styles.demo}>
        <div className={styles.program}>
          <CodeBlock language="csharp" metastring={`{${'value' in result ? OK_LINE : ERR_LINE}}`}>
            {PROGRAM}
          </CodeBlock>
        </div>
        <div className={styles.console}>
          <div className={styles.consoleBar}>console</div>
          <div className={styles.screen}>
            <p className={styles.command}>$ dotnet run</p>
            <label className={styles.stdin}>
              <span aria-hidden>&gt;</span>
              <input
                className={styles.input}
                value={input}
                onChange={(e) => setInput(e.target.value)}
                spellCheck={false}
                aria-label="Amount to withdraw"
              />
            </label>
            <ol className={styles.trace}>
              <TraceLine call={`Parse(${JSON.stringify(input)})`} outcome={steps[0]} />
              <TraceLine call={`EnsurePositive(${amount})`} outcome={steps[1]} />
              <TraceLine call={`Withdraw(${BALANCE}, ${amount})`} outcome={steps[2]} />
            </ol>
            <output className={clsx(styles.output, 'error' in result && styles.outputErr)}>
              {'value' in result ? `${result.value} left` : `denied: ${result.error}`}
            </output>
          </div>
          <div className={styles.presets}>
            <span className={styles.presetsLabel}>try</span>
            {PRESETS.map((p) => (
              <button
                key={p}
                type="button"
                className={clsx(styles.preset, input === p && styles.presetActive)}
                onClick={() => setInput(p)}>
                {JSON.stringify(p)}
              </button>
            ))}
          </div>
        </div>
      </div>
    </section>
  );
}

function StatusLine() {
  const version = useNugetVersion('RResults');
  const downloads = useNugetDownloads('RResults');
  const stars = useGitHubStars(REPO);
  const { siteConfig } = useDocusaurusContext();

  const items: [string, ReactNode][] = [
    ['latest stable', `v${version}`],
    ['downloads', downloads || '—'],
    ['stars', stars || '—'],
    [
      'target',
      <>
        .NET {String(siteConfig.customFields?.dotnetVersion ?? '')} <span className={styles.statusNote}>(C# 15)</span>
      </>,
    ],
    ['license', <Link href={`https://github.com/${REPO}/blob/master/LICENSE`}>Apache-2.0</Link>],
  ];

  return (
    <dl className={styles.status}>
      {items.map(([key, value]) => (
        <div key={key} className={styles.statusItem}>
          <dt>{key}</dt>
          <dd>{value}</dd>
        </div>
      ))}
    </dl>
  );
}

// The flag follows the docs version picked in the navbar: Pre-release installs prereleases too, an
// older release is pinned to itself, and the newest release to the latest stable on NuGet.
function useInstallFlag(): string {
  const latest = useNugetVersion('RResults');
  const { preferredVersion } = useDocsPreferredVersion();
  if (preferredVersion?.name === 'current') return '--prerelease';
  const version = preferredVersion && !preferredVersion.isLast ? preferredVersion.name : latest;
  return `--version ${version}`;
}

type PackageRowProps = { id: string; description: string; index: number; flag: string };

function PackageRow({ id, description, index, flag }: PackageRowProps) {
  const command = `dotnet add package ${id} ${flag}`;
  const { copied, copy } = useCopy(command);

  return (
    <li className={styles.pkg}>
      <span className={styles.pkgIndex}>{String(index + 1).padStart(2, '0')}</span>
      <div className={styles.pkgMain}>
        <Link className={styles.pkgName} href={`https://www.nuget.org/packages/${id}`}>
          {id}
        </Link>
        <span className={styles.pkgDesc}>{description}</span>
      </div>
      <button type="button" className={styles.pkgCmd} onClick={copy} aria-label={`Copy: ${command}`}>
        <span className={styles.pkgDollar}>$</span>
        <code>{command}</code>
        <span className={styles.pkgCopy}>{copied ? 'copied' : 'copy'}</span>
      </button>
    </li>
  );
}

function PackageList() {
  const flag = useInstallFlag();

  return (
    <ol className={styles.pkgList}>
      {PACKAGES.map((p, i) => (
        <PackageRow key={p.id} index={i} flag={flag} {...p} />
      ))}
    </ol>
  );
}

export default function Home(): ReactNode {
  const { siteConfig } = useDocusaurusContext();
  return (
    <Layout title={siteConfig.title} description="Rust-style Option and Result types for C#">
      <main className={clsx('rr-home', styles.home)}>
        <div className={clsx('container', styles.inner)}>
          <Intro />
          <StatusLine />
          <ResultBox />

          <section className={styles.packages}>
            <h2 className={styles.sectionTitle}>
              <span className={styles.sectionMark}>&gt;</span> packages
            </h2>
            <PackageList />
          </section>
        </div>
      </main>
    </Layout>
  );
}
