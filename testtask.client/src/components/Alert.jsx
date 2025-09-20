function Alert({ anomalies }) {
  if (!anomalies || anomalies.length === 0) return null;

  return (
    <div className="alert">
      <strong>Anomaly detected:</strong> {anomalies.length} reading(s) out of expected range (z-score ≥ 3.5).
    </div>
  );
}
export default Alert;