"use client";

type Props = { insights: any[] };

export default function InsightConsole({ insights }: Props) {
  if (!insights || insights.length === 0)
    return <div className="placeholder">AI commentary will appear here.</div>;

  return (
    <div className="console">
      {insights.map((i, idx) => (
        <div key={idx} className={`console-line type-${i.type}`}>
          <span className="timestamp">
            {new Date(i.generatedAt).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })}
          </span>
          <span className="label">{i.type.toUpperCase()}</span>
          <span className="text">{i.message}</span>
        </div>
      ))}
    </div>
  );
}
