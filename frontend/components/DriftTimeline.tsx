"use client";

import { LineChart, Line, XAxis, YAxis, Tooltip, ResponsiveContainer } from "recharts";

type Props = { drift: any[] };

export default function DriftTimeline({ drift }: Props) {
  if (!drift || drift.length === 0)
    return <div className="placeholder">Drift over time will appear here.</div>;

  const data = drift.map((d: any) => ({
    bucket: d.bucket,
    tension: d.tension,
    spread: d.spread,
    volume: d.volume
  }));

  return (
    <div className="chart-container">
      <ResponsiveContainer width="100%" height={220}>
        <LineChart data={data}>
          <XAxis dataKey="bucket" />
          <YAxis />
          <Tooltip />
          <Line type="monotone" dataKey="tension" stroke="#f97316" dot={false} />
          <Line type="monotone" dataKey="spread" stroke="#22c55e" dot={false} />
        </LineChart>
      </ResponsiveContainer>
    </div>
  );
}
