import "./styles/styles.css"

import { useEffect, useReducer, useState } from "react";
import connectToHub from './services/signalr'
import LiveGraph from "./components/LIveGraph";
import Stats from "./components/Stats";
import Alert from "./components/Alert";

const MAX_CLIENT_POINTS = 100000;

function reducer(state, action) {
  switch (action.type) {
    case "BATCH":
      const next = state.concat(action.payload);
      if (next.length > MAX_CLIENT_POINTS) {
        return next.slice(next.length - MAX_CLIENT_POINTS);
      }
      return next;
    default:
      return state;
  }
}

function App() {
  const [readings, dispatch] = useReducer(reducer, []);
  const [aggregates, setAggregates] = useState(null);
  const [anomalies, setAnomalies] = useState([]);

  useEffect(() => {
    
    const conn = connectToHub();

    conn.start().then(() => {
      conn.on("sensorBatch", (payload) => {
        dispatch({ type: "BATCH", payload: payload.readings });
        setAggregates(payload.aggregates);
        setAnomalies(payload.anomalies ?? []);
      });
    }).catch(console.error);

    return () => { conn.stop(); };
  }, []);

  return (
    <div className="container">
      <h2>Real-time Sensor Analytics</h2>
      <Stats aggregates={aggregates} count={readings.length} />
      <Alert anomalies={anomalies} />
      <LiveGraph readings={readings} />
    </div>
  );
}

export default App;