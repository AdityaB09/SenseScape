"use client";

import { useEffect, useState } from "react";
import ClusterGlobe from "../components/ClusterGlobe";
import NarrativePanel from "../components/NarrativePanel";
import DriftTimeline from "../components/DriftTimeline";
import ConflictHeatmap from "../components/ConflictHeatmap";
import InsightConsole from "../components/InsightConsole";

const API_BASE = process.env.NEXT_PUBLIC_API_BASE_URL || "http://localhost:5000";

export default function HomePage() {
  const [loading, setLoading] = useState(true);
  const [narratives, setNarratives] = useState<any[]>([]);
  const [drift, setDrift] = useState<any[]>([]);
  const [insights, setInsights] = useState<any[]>([]);

  const loadAll = async () => {
    setLoading(true);
    try {
      const [nRes, dRes, iRes] = await Promise.all([
        fetch(`${API_BASE}/api/narrative`),
        fetch(`${API_BASE}/api/drift`),
        fetch(`${API_BASE}/api/insight`)
      ]);

      setNarratives(await nRes.json());
      setDrift(await dRes.json());
      setInsights(await iRes.json());
    } catch (err) {
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const seedDemo = async () => {
    await fetch(`${API_BASE}/api/ingestion/demo-seed`, { method: "POST" });
    await loadAll();
  };

  useEffect(() => {
    loadAll();
  }, []);

  return (
    <div className="page">
      <header className="header">
        <div>
          <div className="brand">SenseScape.NET</div>
          <div className="tagline">See how the world feels — not just what it says.</div>
        </div>
        <div className="actions">
          <button onClick={seedDemo}>Load Demo Data</button>
          <button onClick={loadAll}>Refresh</button>
        </div>
      </header>

      {loading && <div className="banner">Processing the emotional landscape…</div>}

      <main className="main-grid">
        <section className="panel panel-large">
          <h2>🌐 SenseScape Map</h2>
          <ClusterGlobe narratives={narratives} />
        </section>

        <section className="panel">
          <h2>🧭 Narrative Explorer</h2>
          <NarrativePanel narratives={narratives} />
        </section>

        <section className="panel">
          <h2>⏳ Drift Timeline</h2>
          <DriftTimeline drift={drift} />
        </section>

        <section className="panel">
          <h2>⚡ Conflict Heatmap</h2>
          <ConflictHeatmap drift={drift} />
        </section>

        <section className="panel panel-wide">
          <h2>🤖 AI Insight Console</h2>
          <InsightConsole insights={insights} />
        </section>
      </main>
    </div>
  );
}
