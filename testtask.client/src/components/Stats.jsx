function Stats({ aggregates, count }) {
  if (!aggregates) return null;
  const { min, max, mean, stdDev, windowStartUtc, windowEndUtc } = aggregates;

  return (
    <div className="card">
      <h3>Aggregated Stats (last batch)</h3>
      <div className="grid">
        <div>Points (client): <b>{count.toLocaleString()}</b></div>
        <div>Min: <b>{min.toFixed(2)}</b></div>
        <div>Max: <b>{max.toFixed(2)}</b></div>
        <div>Mean: <b>{mean.toFixed(2)}</b></div>
        <div>StdDev: <b>{stdDev.toFixed(2)}</b></div>
        <div>Window: <b>{new Date(windowStartUtc).toLocaleTimeString()} – {new Date(windowEndUtc).toLocaleTimeString()}</b></div>
      </div>
    </div>
  );
}

export default Stats;