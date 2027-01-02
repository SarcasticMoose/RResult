import type { ReactNode } from 'react';
import clsx from 'clsx';
import styles from './styles.module.css';

export type Tone = 'ok' | 'err' | 'none';

// A case value such as Some(42) or Err("too big"), colored like the app icon:
// cream for success, orange for failure, dashed grey for an empty or unset value.
export function Chip({ tone, children }: { tone: Tone; children: ReactNode }): ReactNode {
  return <span className={clsx(styles.chip, styles[tone])}>{children}</span>;
}

export function Figure({
  title,
  caption,
  children,
}: {
  title: string;
  caption?: ReactNode;
  children: ReactNode;
}): ReactNode {
  return (
    <figure className={styles.figure}>
      <div className={styles.figureHeader}>{title}</div>
      <div className={styles.figureBody}>{children}</div>
      {caption && <figcaption className={styles.caption}>{caption}</figcaption>}
    </figure>
  );
}

export function StepNav({
  step,
  count,
  onChange,
}: {
  step: number;
  count: number;
  onChange: (step: number) => void;
}): ReactNode {
  return (
    <div className={styles.stepNav}>
      <button
        type="button"
        className={styles.button}
        disabled={step === 0}
        onClick={() => onChange(step - 1)}>
        ◀ prev
      </button>
      <span className={styles.stepCount}>
        step {step + 1} / {count}
      </span>
      <button
        type="button"
        className={styles.button}
        disabled={step === count - 1}
        onClick={() => onChange(step + 1)}>
        next ▶
      </button>
    </div>
  );
}

export function Choice<T extends string>({
  label,
  options,
  value,
  onChange,
}: {
  label: string;
  options: { value: T; label: ReactNode }[];
  value: T;
  onChange: (value: T) => void;
}): ReactNode {
  return (
    <div className={styles.choice} role="radiogroup" aria-label={label}>
      <span className={styles.choiceLabel}>{label}</span>
      {options.map((o) => (
        <button
          key={o.value}
          type="button"
          role="radio"
          aria-checked={o.value === value}
          className={clsx(styles.button, o.value === value && styles.buttonActive)}
          onClick={() => onChange(o.value)}>
          {o.label}
        </button>
      ))}
    </div>
  );
}

// A tiny C# highlighter. Prism only loads C# in the browser, so using it here would
// render differently on the server; these few token kinds are enough for short snippets.
const TOKENS =
  /(\/\/.*$)|(\$?"(?:[^"\\]|\\.)*")|\b(var|new|static|switch|return|default|null|true|false|int|string|bool)\b|\b(\d+)\b|\b([A-Z][A-Za-z0-9]*)\b/g;

export function Code({ children }: { children: string }): ReactNode {
  const parts: ReactNode[] = [];
  let last = 0;
  for (const m of children.matchAll(TOKENS)) {
    const start = m.index ?? 0;
    if (start > last) parts.push(children.slice(last, start));
    const kind = m[1] ? 'comment' : m[2] ? 'string' : m[3] ? 'keyword' : m[4] ? 'number' : 'type';
    parts.push(
      <span key={start} className={styles[`tk_${kind}`]}>
        {m[0]}
      </span>,
    );
    last = start + m[0].length;
  }
  if (last < children.length) parts.push(children.slice(last));
  return <>{parts}</>;
}

type CodeLine = {
  code: string;
  marker?: string;
  note?: ReactNode;
  dim?: boolean;
};

export function CodePanel({
  lines,
  active,
  onSelect,
}: {
  lines: CodeLine[];
  active?: number;
  onSelect?: (index: number) => void;
}): ReactNode {
  return (
    <div className={styles.code} role="list">
      {lines.map((line, i) => (
        <div
          key={i}
          role="listitem"
          className={clsx(
            styles.codeLine,
            i === active && styles.codeLineActive,
            line.dim && styles.codeLineDim,
            onSelect && line.marker && styles.codeLineClickable,
          )}
          onClick={onSelect && line.marker ? () => onSelect(i) : undefined}>
          <span className={styles.marker}>{line.marker ?? ''}</span>
          <span className={styles.codeText}>
            <Code>{line.code || ' '}</Code>
          </span>
          {line.note && <span className={styles.codeNote}>{line.note}</span>}
        </div>
      ))}
    </div>
  );
}
