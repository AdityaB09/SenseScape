"use client";

type Props = {
  narratives: any[];
};

const emotionColor = (emotion: string) => {
  switch (emotion) {
    case "Joy":
      return "#22c55e";
    case "Anger":
      return "#f97316";
    case "Fear":
      return "#eab308";
    case "Sadness":
      return "#3b82f6";
    default:
      return "#64748b";
  }
};

export default function ClusterGlobe({ narratives }: Props) {
  if (!narratives || narratives.length === 0) {
    return <div className="placeholder">No narratives yet. Load demo or ingest data.</div>;
  }

  return (
    <div className="globe">
      {narratives.map((n, idx) => {
        const angle = (idx / narratives.length) * 2 * Math.PI;
        const radius = 40 + (n.documentCount || 1) * 2;
        const x = 50 + radius * Math.cos(angle);
        const y = 50 + radius * Math.sin(angle);

        return (
          <div
            key={n.id}
            className="node"
            style={{
              left: `${x}%`,
              top: `${y}%`,
              backgroundColor: emotionColor(n.dominantEmotion)
            }}
          >
            <span className="node-label">{n.title ?? `Cluster ${n.id}`}</span>
          </div>
        );
      })}
    </div>
  );
}
