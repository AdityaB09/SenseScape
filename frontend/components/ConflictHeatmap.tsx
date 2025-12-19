"use client";

type Props = { drift: any[] };

export default function ConflictHeatmap({ drift }: Props) {
  if (!drift || drift.length === 0)
    return <div className="placeholder">Conflict zones will appear here.</div>;

  const buckets = Array.from(new Set(drift.map((d: any) => d.bucket)));
  const clusters = Array.from(new Set(drift.map((d: any) => d.clusterId)));

  const cellValue = (bucket: string, clusterId: number) => {
    const point = drift.find((d: any) => d.bucket === bucket && d.clusterId === clusterId);
    if (!point) return 0;
    return point.tension;
  };

  return (
    <div className="heatmap">
      <div className="heatmap-header">
        {buckets.map((b) => (
          <div key={b} className="heatmap-label">
            {b.slice(5)}
          </div>
        ))}
      </div>
      <div className="heatmap-body">
        {clusters.map((c) => (
          <div key={c} className="heatmap-row">
            {buckets.map((b) => {
              const v = cellValue(b, c);
              const intensity = Math.min(1, Math.max(0, v));
              const bg = `rgba(248,113,113,${0.15 + intensity * 0.8})`;
              return (
                <div key={b} className="heatmap-cell" style={{ backgroundColor: bg }}>
                  <span>{v.toFixed(2)}</span>
                </div>
              );
            })}
          </div>
        ))}
      </div>
    </div>
  );
}
