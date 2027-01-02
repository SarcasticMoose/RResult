import type { ReactNode } from 'react';
import Link from '@docusaurus/Link';
import useBaseUrl from '@docusaurus/useBaseUrl';
import styles from './styles.module.css';

type FooterLink = { label: string; to?: string; href?: string };

const GROUPS: { title: string; links: FooterLink[] }[] = [
  {
    title: 'docs',
    links: [
      { label: 'Installation', to: '/docs/installation' },
      { label: 'API reference', to: '/api' },
    ],
  },
  {
    title: 'project',
    links: [
      { label: 'GitHub', href: 'https://github.com/SarcasticMoose/RResults' },
      { label: 'NuGet', href: 'https://www.nuget.org/packages/RResults' },
      { label: 'Changelog', href: 'https://github.com/SarcasticMoose/RResults/blob/master/CHANGELOG.md' },
    ],
  },
  {
    title: 'contact',
    links: [
      { label: 'LinkedIn', href: 'https://www.linkedin.com/in/jakub-tokarczyk/' },
      { label: 'Email', href: 'mailto:jakub.tokarczyk00@outlook.com' },
    ],
  },
];

export default function Footer(): ReactNode {
  const logo = useBaseUrl('/img/logo-wordmark.svg');

  return (
    <footer className={styles.footer}>
      <div className={styles.inner}>
        <div className={styles.brand}>
          <img className={styles.logo} src={logo} alt="RResults" width={154} height={45} />
          <p className={styles.tagline}>Rust-style Option and Result types for C#.</p>
          <p className={styles.install}>
            <span className={styles.dollar}>$</span> dotnet add package RResults
          </p>
        </div>

        <nav className={styles.groups} aria-label="Footer">
          {GROUPS.map((group) => (
            <div key={group.title} className={styles.group}>
              <span className={styles.groupTitle}>
                <span className={styles.mark}>&gt;</span> {group.title}
              </span>
              {group.links.map((link) => (
                <Link key={link.label} className={styles.link} to={link.to} href={link.href}>
                  {link.label}
                  {link.href && <span className={styles.external} aria-hidden>↗</span>}
                </Link>
              ))}
            </div>
          ))}
        </nav>
      </div>

      <div className={styles.bottom}>
        <span>© {new Date().getFullYear()} RResults</span>
        <span>
          <Link href="https://github.com/SarcasticMoose/RResults/blob/master/LICENSE">Apache-2.0</Link> · built with
          Docusaurus
        </span>
      </div>
    </footer>
  );
}
