import { Fragment, type ReactNode } from 'react';
import clsx from 'clsx';
import { Code, Figure } from './shared';
import styles from './styles.module.css';

type Case = {
  name: string;
  record: string;
  meaning: string;
  tone: 'ok' | 'err' | 'none';
};

const TYPES: Record<'option' | 'result', { type: string; title: string; cases: Case[] }> = {
  option: {
    type: 'Option<T>',
    title: 'Option<T>: one of two cases',
    cases: [
      {
        name: 'Some<T>',
        record: 'record struct Some<T>(T Value)',
        meaning: 'a value is present',
        tone: 'ok',
      },
      {
        name: 'None',
        record: 'record struct None',
        meaning: 'no value, carries nothing',
        tone: 'none',
      },
    ],
  },
  result: {
    type: 'Result<T, TError>',
    title: 'Result<T, TError>: one of two cases',
    cases: [
      {
        name: 'Ok<T>',
        record: 'record struct Ok<T>(T Value)',
        meaning: 'the operation succeeded',
        tone: 'ok',
      },
      {
        name: 'Err<TError>',
        record: 'record struct Err<TError>(TError Error)',
        meaning: 'the operation failed',
        tone: 'err',
      },
    ],
  },
};

export default function Anatomy({ type }: { type: 'option' | 'result' }): ReactNode {
  const t = TYPES[type];
  return (
    <Figure
      title={t.title}
      caption={
        <>
          A value of type <code>{t.type}</code> is always exactly one of these cases, never both.
        </>
      }>
      <div className={styles.anatomy}>
        <div className={styles.anatomyType}>
          <span>
            <Code>{t.type}</Code>
          </span>
          <span className={styles.anatomyEq}>=</span>
        </div>
        {t.cases.map((c, i) => (
          <Fragment key={c.name}>
            {i > 0 && <span className={styles.anatomyOr}>|</span>}
            <div className={clsx(styles.anatomyCase, styles[c.tone])}>
              <div className={styles.anatomyName}>{c.name}</div>
              <div className={styles.anatomyRecord}>
                <Code>{c.record}</Code>
              </div>
              <div className={styles.anatomyMeaning}>{c.meaning}</div>
            </div>
          </Fragment>
        ))}
      </div>
    </Figure>
  );
}
