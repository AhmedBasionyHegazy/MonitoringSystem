import { useEffect, useState, useRef } from "react";
import signalRService from "../services/signalrService";
import MetricChart from "../components/MetricChart";

export default function DashboardPage() {
  const [metrics, setMetrics] = useState<any[]>([]);
  const [status, setStatus] = useState<"connecting" | "connected" | "error">("connecting");
  const connectionStartedRef = useRef(false);

  useEffect(() => {
    if (connectionStartedRef.current) return;
    connectionStartedRef.current = true;

    const startConnection = async () => {
      try {
        console.log("🔌 Starting SignalR connection...");
        await signalRService.start();
        setStatus("connected");
        console.log("✅ Connection established");
      } catch (err) {
        console.error("❌ SignalR Connection Failed:", err);
        setStatus("error");
      }
    };

    // Setup listener BEFORE starting connection
    signalRService.onMetric((metric) => {
      console.log("📊 Metric received, updating state:", metric);
      setMetrics(prev => {
        const updated = [...prev, metric];
        console.log("📈 Metrics array now has", updated.length, "items");
        return updated.length > 25 ? updated.slice(1) : updated;
      });
    });

    startConnection();

    return () => {
      console.log("🔌 Component unmounting");
    };
  }, []);

  return (
    <div style={styles.dashboardLayout}>
      <aside style={styles.sidebar}>
        <div style={styles.brandContainer}>
          <div style={styles.logoIcon}>M</div>
          <h2 style={styles.brandName}>Monitoring</h2>
        </div>
        <nav style={styles.navStack}>
          <div style={styles.navItemActive}>Dashboard</div>
          <div style={styles.navItem}>System Logs</div>
          <div style={styles.navItem}>Alerts</div>
          <div style={styles.navItem}>Settings</div>
        </nav>
      </aside>

      <main style={styles.mainContent}>
        <header style={styles.header}>
          <div>
            <h1 style={styles.title}>System Overview</h1>
            <p style={styles.subtitle}>Real-time performance metrics from Ahmed Hegazy</p>
          </div>
          
          <div style={{
            ...styles.statusBadge,
            backgroundColor: status === "connected" ? "#dcfce7" : status === "connecting" ? "#fef3c7" : "#fee2e2",
            color: status === "connected" ? "#166534" : status === "connecting" ? "#92400e" : "#991b1b"
          }}>
            <span style={{
              ...styles.statusDot,
              backgroundColor: status === "connected" ? "#22c55e" : status === "connecting" ? "#f59e0b" : "#ef4444"
            }}></span>
            {status === "connected" ? "Live Connection" : status === "connecting" ? "Connecting..." : "Connection Lost"}
          </div>
        </header>

        <div style={{ display: 'flex', gap: '8px', marginBottom: '1.5rem' }}>
          <button 
            onClick={async () => {
              try {
                const response = await fetch('http://localhost:5273/api/test/seed-data', {
                  method: 'POST'
                });
                const result = await response.json();
                console.log('Seed result:', result);
              } catch (err) {
                console.error('Failed to seed:', err);
              }
            }}
            style={styles.button}
          >
            Seed Test Data
          </button>

          <button 
            onClick={async () => {
              try {
                const response = await fetch('http://localhost:5273/api/test/check-db');
                const result = await response.json();
                console.log('Database check:', result);
              } catch (err) {
                console.error('Failed to check DB:', err);
              }
            }}
            style={{...styles.button, backgroundColor: '#10b981'}}
          >
            Check DB
          </button>

          <button 
            onClick={async () => {
              try {
                const response = await fetch('http://localhost:5273/api/test/trigger-broadcast');
                const result = await response.json();
                console.log('Manual broadcast triggered:', result);
              } catch (err) {
                console.error('Failed to trigger broadcast:', err);
              }
            }}
            style={{...styles.button, backgroundColor: '#38bdf8'}}
          >
            Test Broadcast
          </button>
        </div>

        <div style={styles.card}>
          <div style={styles.cardHeader}>
            <h3 style={styles.cardTitle}>Live Resource Usage</h3>
            <span style={styles.cardTag}>
              Updates every second • {metrics.length} data points
            </span>
          </div>
          
<div style={styles.chartWrapper}>
  {metrics.length > 0 ? (
    <MetricChart data={metrics} />
  ) : (
    <div style={styles.emptyState}>
      <p>
        {status === "connected" 
          ? "Connected! Waiting for data stream..." 
          : status === "connecting"
          ? "Establishing connection..."
          : "Connection failed. Please refresh."}
      </p>
    </div>
  )}
</div>
        </div>
      </main>
    </div>
  );
}

const styles: Record<string, React.CSSProperties> = {
  dashboardLayout: {
    display: 'flex',
    minHeight: '100vh',
    backgroundColor: '#f8fafc',
    fontFamily: '"Inter", system-ui, sans-serif',
    color: '#1e293b'
  },
  sidebar: {
    width: '260px',
    backgroundColor: '#0f172a',
    color: '#f8fafc',
    padding: '2rem 1.5rem',
    display: 'flex',
    flexDirection: 'column'
  },
  brandContainer: {
    display: 'flex',
    alignItems: 'center',
    gap: '12px',
    marginBottom: '3rem'
  },
  logoIcon: {
    width: '32px',
    height: '32px',
    backgroundColor: '#38bdf8',
    borderRadius: '8px',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'center',
    fontWeight: 'bold',
    color: '#0f172a'
  },
  brandName: {
    fontSize: '1.25rem',
    margin: 0,
    fontWeight: 700,
    letterSpacing: '-0.5px'
  },
  navStack: {
    display: 'flex',
    flexDirection: 'column',
    gap: '8px'
  },
  navItemActive: {
    padding: '12px 16px',
    backgroundColor: '#1e293b',
    borderRadius: '8px',
    color: '#38bdf8',
    cursor: 'pointer',
    fontWeight: 600
  },
  navItem: {
    padding: '12px 16px',
    borderRadius: '8px',
    color: '#94a3b8',
    cursor: 'pointer',
    transition: '0.2s'
  },
  mainContent: {
    flex: 1,
    padding: '2.5rem 3rem',
    overflowY: 'auto'
  },
  header: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'flex-start',
    marginBottom: '2.5rem'
  },
  title: {
    fontSize: '1.875rem',
    margin: '0 0 4px 0',
    fontWeight: 700
  },
  subtitle: {
    color: '#64748b',
    margin: 0
  },
  statusBadge: {
    padding: '6px 14px',
    borderRadius: '20px',
    fontSize: '0.813rem',
    fontWeight: 600,
    display: 'flex',
    alignItems: 'center',
    gap: '8px',
    border: '1px solid rgba(0,0,0,0.05)'
  },
  statusDot: {
    width: '8px',
    height: '8px',
    borderRadius: '50%'
  },
  button: {
    padding: '8px 16px',
    backgroundColor: '#f59e0b',
    color: 'white',
    border: 'none',
    borderRadius: '8px',
    cursor: 'pointer',
    fontWeight: 600,
    fontSize: '14px'
  },
  card: {
    backgroundColor: '#ffffff',
    borderRadius: '16px',
    border: '1px solid #e2e8f0',
    boxShadow: '0 4px 6px -1px rgba(0, 0, 0, 0.1)',
    padding: '1.5rem'
  },
  cardHeader: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: '2rem'
  },
  cardTitle: {
    margin: 0,
    fontSize: '1.125rem',
    fontWeight: 600
  },
  cardTag: {
    fontSize: '0.75rem',
    backgroundColor: '#f1f5f9',
    padding: '4px 8px',
    borderRadius: '4px',
    color: '#64748b'
  },
  chartWrapper: {
    height: '400px',
    width: '100%',
    position: 'relative'
  },
  emptyState: {
    height: '100%',
    display: 'flex',
    flexDirection: 'column',
    alignItems: 'center',
    justifyContent: 'center',
    color: '#94a3b8',
    border: '2px dashed #e2e8f0',
    borderRadius: '12px'
  }
};