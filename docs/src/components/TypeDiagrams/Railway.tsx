import { useState, type ReactNode } from 'react';
import clsx from 'clsx';
import { Chip, Choice, CodePanel, Figure, StepNav } from './shared';
import styles from './styles.module.css';

// Railway diagram: a result travels on the Ok track or the Err track. Each combinator works
// on one track and lets values on the other pass through untouched.

type Kind = 'source' | 'ok' | 'bind' | 'err' | 'merge';
type Track = 'ok' | 'err' | 'out';
type Stop = { track: Track; value: string; skipped?: boolean };

const STATIONS: { label: string; code: string; kind: Kind }[] = [
  { label: 'Parse', code: 'var number = Parse(input)', kind: 'source' },
  { label: 'Map', code: '    .Map(n => n * 2)', kind: 'ok' },
  { label: 'AndThen', code: '    .AndThen(CheckRange)', kind: 'bind' },
  { label: 'MapError', code: '    .MapError(e => $"invalid input: {e}")', kind: 'err' },
  { label: 'UnwrapOr', code: '    .UnwrapOr(0);', kind: 'merge' },
];

const INPUTS: { id: string; label: string; stops: Stop[] }[] = [
  {
    id: '21',
    label: '"21"',
    stops: [
      { track: 'ok', value: 'Ok(21)' },
      { track: 'ok', value: 'Ok(42)' },
      { track: 'ok', value: 'Ok(42)' },
      { track: 'ok', value: 'Ok(42)', skipped: true },
      { track: 'out', value: '42' },
    ],
  },
  {
    id: 'abc',
    label: '"abc"',
    stops: [
      { track: 'err', value: 'Err("not a number")' },
      { track: 'err', value: 'Err("not a number")', skipped: true },
      { track: 'err', value: 'Err("not a number")', skipped: true },
      { track: 'err', value: 'Err("invalid input: not a number")' },
      { track: 'out', value: '0' },
    ],
  },
  {
    id: '80',
    label: '"80"',
    stops: [
      { track: 'ok', value: 'Ok(80)' },
      { track: 'ok', value: 'Ok(160)' },
      { track: 'err', value: 'Err("too big")' },
      { track: 'err', value: 'Err("invalid input: too big")' },
      { track: 'out', value: '0' },
    ],
  },
];

const W = 760;
const H = 210;
const SRC_X = 34;
const Y_OK = 62;
const Y_ERR = 158;
const Y_OUT = (Y_OK + Y_ERR) / 2;
const XS = [128, 278, 428, 578, 698];
const MERGE = XS.length - 1;

function y(track: Track): number {
  return track === 'ok' ? Y_OK : track === 'err' ? Y_ERR : Y_OUT;
}

function Node({ x, y: cy, live }: { x: number; y: number; live: boolean }): ReactNode {
  return live ? (
    <rect className={styles.railNode} x={x - 7} y={cy - 7} width={14} height={14} />
  ) : (
    <circle className={styles.railPass} cx={x} cy={cy} r={3.5} />
  );
}

export default function Railway(): ReactNode {
  const [inputId, setInputId] = useState(INPUTS[0].id);
  const [step, setStep] = useState(0);
  const input = INPUTS.find((i) => i.id === inputId)!;
  const current = input.stops[step];

  // The path the value has taken so far, as colored segments.
  const points: { x: number; y: number; track: Track }[] = [{ x: SRC_X, y: Y_OUT, track: 'out' }];
  input.stops.slice(0, step + 1).forEach((stop, i) => {
    const prev = i > 0 ? input.stops[i - 1].track : null;
    if (prev === 'ok' && stop.track === 'err') points.push({ x: XS[i], y: Y_OK, track: 'ok' });
    points.push({ x: XS[i], y: y(stop.track), track: stop.track });
  });
  const segments = points.slice(1).map((p, i) => {
    const from = points[i];
    const track = p.track === 'out' ? from.track : p.track;
    return { from, to: p, track };
  });

  const tx = XS[step];
  const ty = y(current.track);
  const labelY = current.track === 'ok' ? -18 : 28;

  const lines = STATIONS.map((s, i) => {
    const stop = input.stops[i];
    let note: ReactNode = null;
    if (i <= step) {
      note = stop.skipped ? (
        <span className={styles.skipped}>skipped</span>
      ) : (
        <>→ {stop.value}</>
      );
    }
    return { code: s.code, marker: `L${i + 1}`, note, dim: i > step };
  });

  return (
    <Figure
      title="Chaining on two tracks"
      caption="Map and AndThen only run on the Ok track, MapError only on the Err track. AndThen is the only step that can move a value from Ok to Err. UnwrapOr joins both tracks into a plain int.">
      <Choice
        label="input"
        value={inputId}
        onChange={(v) => {
          setInputId(v);
          setStep(0);
        }}
        options={INPUTS.map((i) => ({ value: i.id, label: i.label }))}
      />

      <svg className={styles.rail} viewBox={`0 0 ${W} ${H}`} role="img" aria-label="Railway diagram">
        {/* Station names */}
        {STATIONS.map((s, i) => (
          <text
            key={s.label}
            x={XS[i]}
            y={20}
            className={clsx(styles.railLabel, i === step && styles.railLabelActive)}>
            {s.label}
          </text>
        ))}

        {/* Source splits onto both tracks */}
        <path
          className={styles.railFeed}
          d={`M${SRC_X} ${Y_OUT} L${XS[0]} ${Y_OK} M${SRC_X} ${Y_OUT} L${XS[0]} ${Y_ERR}`}
        />
        <circle className={styles.railSource} cx={SRC_X} cy={Y_OUT} r={5} />
        <text className={styles.railSmall} x={SRC_X} y={Y_OUT + 22}>
          input
        </text>

        {/* The two tracks, joining at UnwrapOr */}
        <path
          className={styles.railOk}
          d={`M${XS[0]} ${Y_OK} H${XS[MERGE - 1]} L${XS[MERGE]} ${Y_OUT}`}
        />
        <path
          className={styles.railErr}
          d={`M${XS[0]} ${Y_ERR} H${XS[MERGE - 1]} L${XS[MERGE]} ${Y_OUT}`}
        />
        <path className={styles.railFeed} d={`M${XS[MERGE]} ${Y_OUT} H${W - 14}`} />
        <text className={styles.railSmall} x={W - 24} y={Y_OUT - 10}>
          int
        </text>
        <text className={styles.railTrackName} x={(XS[0] + XS[1]) / 2} y={Y_OK - 9}>
          Ok track
        </text>
        <text
          className={clsx(styles.railTrackName, styles.railTrackNameErr)}
          x={(XS[0] + XS[1]) / 2}
          y={Y_ERR + 19}>
          Err track
        </text>

        {/* AndThen can drop a value onto the Err track */}
        {STATIONS.map((s, i) =>
          s.kind === 'bind' ? (
            <path
              key={s.label}
              className={styles.railBranch}
              d={`M${XS[i]} ${Y_OK} V${Y_ERR - 10}`}
              markerEnd="url(#rail-arrow)"
            />
          ) : null,
        )}
        <defs>
          <marker
            id="rail-arrow"
            viewBox="0 0 10 10"
            refX="5"
            refY="5"
            markerWidth="6"
            markerHeight="6"
            orient="auto-start-reverse">
            <path d="M0 0 L10 5 L0 10 z" className={styles.railArrow} />
          </marker>
        </defs>

        {/* Stations: a square where the step runs, a small dot where values pass through */}
        {STATIONS.map((s, i) =>
          s.kind === 'merge' ? (
            <Node key={s.label} x={XS[i]} y={Y_OUT} live />
          ) : (
            <g key={s.label}>
              <Node x={XS[i]} y={Y_OK} live={s.kind !== 'err'} />
              <Node x={XS[i]} y={Y_ERR} live={s.kind === 'source' || s.kind === 'err'} />
            </g>
          ),
        )}

        {/* Path taken so far */}
        {segments.map((seg, i) => (
          <line
            key={i}
            className={clsx(styles.railTrail, seg.track === 'err' && styles.railTrailErr)}
            x1={seg.from.x}
            y1={seg.from.y}
            x2={seg.to.x}
            y2={seg.to.y}
          />
        ))}

        {/* The value itself */}
        <g className={styles.railToken} style={{ transform: `translate(${tx}px, ${ty}px)` }}>
          <circle
            r={9}
            className={clsx(
              styles.railTokenDot,
              current.track === 'err' && styles.railTokenErr,
              current.track === 'out' && styles.railTokenOut,
            )}
          />
          <text className={styles.railValue} y={labelY}>
            {current.value}
          </text>
        </g>
      </svg>

      <CodePanel lines={lines} active={step} onSelect={setStep} />
      <div className={styles.output}>
        <span className={styles.outputLabel}>after L{step + 1}</span>
        <span className={styles.outputArrow}>=</span>
        <Chip tone={current.track === 'err' ? 'err' : 'ok'}>{current.value}</Chip>
      </div>
      <StepNav step={step} count={STATIONS.length} onChange={setStep} />
    </Figure>
  );
}
