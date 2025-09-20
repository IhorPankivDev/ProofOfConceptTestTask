import { useMemo } from "react";
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip } from "recharts";
import '../styles/styles.css'

function LiveGraph({ readings }) {
  const data = useMemo(() =>
    readings.map(r => ({
      t: new Date(r.timestampUtc).toLocaleTimeString(),
      v: r.value
    })), [readings]);

  return (
    <div className="card">
      <h3>Live Sensor Values</h3>
      <LineChart width={1000} height={300} data={data}>
        <CartesianGrid strokeDasharray="3 3" />
        <XAxis dataKey="t" />
        <YAxis />
        <Tooltip />
        <Line type="monotone" dataKey="v" dot={false} isAnimationActive={false} />
      </LineChart>
    </div>
  );
}

export default LiveGraph;