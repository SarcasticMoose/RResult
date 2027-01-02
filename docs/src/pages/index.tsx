import { useState, type CSSProperties, type ReactNode } from 'react';
import clsx from 'clsx';
import Link from '@docusaurus/Link';
import useDocusaurusContext from '@docusaurus/useDocusaurusContext';
import Layout from '@theme/Layout';
import Heading from '@theme/Heading';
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

const PRESETS = ['21', 'abc', ' -7 ', '99999999999'];

// Same rules as int.TryParse with the default NumberStyles.Integer:
// optional surrounding whitespace, optional sign, digits, within the Int32 range.
function tryParseInt(input: string): number | null {
  if (!/^\s*[+-]?\d+\s*$/.test(input)) return null;
  const value = Number(input.trim());
  return value >= -2147483648 && value <= 2147483647 ? value : null;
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
        <p className={styles.prompt}>
          <span className={styles.promptPath}>~/rresults</span>
          <span className={styles.promptSep}>on</span>
          <span className={styles.promptBranch}>option · result</span>
          <span className={styles.cursor} aria-hidden />
        </p>
        <TypedTitle />
      </div>

      <div className={clsx(styles.introSide, styles.reveal)}>
        <p className={styles.lead}>
          Rust's <code>Option&lt;T&gt;</code> and <code>Result&lt;T, TError&gt;</code> for C#. A method returns its
          error instead of throwing it, so the caller sees the failure in the signature. Pattern matching doesn't
          allocate, and the library works with Native AOT.
        </p>
        <div className={styles.actions}>
          <Link className={clsx(styles.btn, styles.btnPrimary)} to="/docs/installation">
            Get started <span aria-hidden>→</span>
          </Link>
          <Link className={clsx(styles.btn, styles.btnGhost)} href={`https://github.com/${REPO}`}>
            GitHub
          </Link>
        </div>
      </div>
    </div>
  );
}

// One code panel: the Parse() call on top, the two match arms below. Typing an input lights the arm Parse() returns.
function ResultBox() {
  const [input, setInput] = useState('21');
  const value = tryParseInt(input);
  const isOk = value !== null;

  return (
    <section className={styles.demo} aria-label="Try Result">
      <div className={styles.demoBar}>
        <label className={styles.codeLine}>
          <span className={styles.kw}>var</span> result = <span className={styles.fn}>Parse</span>(
          <span className={styles.str}>"</span>
          <input
            className={styles.input}
            value={input}
            onChange={(e) => setInput(e.target.value)}
            spellCheck={false}
            style={{ width: `${Math.max(2, input.length) + 0.5}ch` }}
            aria-label="Input passed to Parse"
          />
          <span className={styles.str}>"</span>);
        </label>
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

      <div className={styles.box} aria-live="polite">
        <div className={clsx(styles.cell, styles.cellOk, isOk && styles.cellActive)}>
          <div className={styles.cellHead}>
            <span className={styles.led} aria-hidden />
            <span className={styles.cellLabel}>Ok&lt;int&gt;</span>
            <span className={styles.cellValue}>{isOk ? value : '—'}</span>
          </div>
          <code className={styles.cellCode}>
            <span className={styles.type}>Ok</span>&lt;<span className={styles.type}>int</span>&gt;(
            <span className={styles.kw}>var</span> value) =&gt; value
          </code>
        </div>

        <div className={clsx(styles.cell, styles.cellErr, !isOk && styles.cellActive)}>
          <div className={styles.cellHead}>
            <span className={styles.led} aria-hidden />
            <span className={styles.cellLabel}>Err&lt;ParseError&gt;</span>
            <span className={styles.cellValue}>{isOk ? '—' : 'Could not parse input'}</span>
          </div>
          <code className={styles.cellCode}>
            <span className={styles.type}>Err</span>&lt;<span className={styles.type}>ParseError</span>&gt;(
            <span className={styles.kw}>var</span> e) =&gt; e.Message
          </code>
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

  const items: [string, string][] = [
    ['latest stable', `v${version}`],
    ['downloads', downloads || '—'],
    ['stars', stars || '—'],
    ['target', `.NET ${siteConfig.customFields?.dotnetVersion ?? ''}`],
    ['license', 'Apache-2.0'],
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

function PackageRow({ id, description, index }: { id: string; description: string; index: number }) {
  const command = `dotnet add package ${id}`;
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

export default function Home(): ReactNode {
  const { siteConfig } = useDocusaurusContext();
  return (
    <Layout title={siteConfig.title} description="Rust-style Option and Result types for C#">
      <main className={clsx('rr-home', styles.home)}>
        <div className={clsx('container', styles.inner)}>
          <Intro />
          <ResultBox />
          <StatusLine />

          <section className={styles.packages}>
            <h2 className={styles.sectionTitle}>
              <span className={styles.sectionMark}>&gt;</span> packages
            </h2>
            <ol className={styles.pkgList}>
              {PACKAGES.map((p, i) => (
                <PackageRow key={p.id} index={i} {...p} />
              ))}
            </ol>
          </section>
        </div>
      </main>
    </Layout>
  );
}
