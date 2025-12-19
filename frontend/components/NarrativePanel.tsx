"use client";

type Props = { narratives: any[] };

export default function NarrativePanel({ narratives }: Props) {
  if (!narratives || narratives.length === 0)
    return <div className="placeholder">Narratives will appear here.</div>;

  return (
    <div className="cards">
      {narratives.map((n) => (
        <article key={n.id} className="card">
          <div className="pill-row">
            <span className="pill">{n.dominantEmotion}</span>
            <span className="pill secondary">{n.documentCount} voices</span>
            <span className="pill secondary">Tension {n.tensionScore?.toFixed(2)}</span>
          </div>
          <h3>{n.title}</h3>
          <p className="summary">{n.summary}</p>
          <div className="mini-section">
            <strong>They fear:</strong> <span>{n.fears}</span>
          </div>
          <div className="mini-section">
            <strong>They oppose:</strong> <span>{n.opposes}</span>
          </div>
          <div className="mini-section subtle">
            Confidence: <span>{n.confidenceLabel}</span>
          </div>
        </article>
      ))}
    </div>
  );
}
