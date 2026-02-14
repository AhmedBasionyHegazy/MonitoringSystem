import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, Legend } from 'recharts';

export default function MetricChart({ data }: { data: any[] }) {
  return (
    <ResponsiveContainer width="100%" height="100%">
      <LineChart data={data} margin={{ top: 5, right: 30, left: 20, bottom: 5 }}>
        <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#e2e8f0" />
        <XAxis 
          dataKey="timestamp" 
          stroke="#94a3b8" 
          fontSize={12} 
          tickLine={false} 
          axisLine={false}
        />
        <YAxis 
          stroke="#94a3b8" 
          fontSize={12} 
          tickLine={false} 
          axisLine={false} 
          domain={[0, 100]}
        />
        <Tooltip 
          contentStyle={{ 
            borderRadius: '8px', 
            border: 'none', 
            boxShadow: '0 4px 6px -1px rgb(0 0 0 / 0.1)',
            backgroundColor: 'white'
          }}
        />
        <Legend />
        <Line 
          type="monotone" 
          dataKey="cpuUsage" 
          stroke="#38bdf8" 
          strokeWidth={3} 
          dot={{ r: 4, fill: '#38bdf8' }} 
          activeDot={{ r: 6 }} 
          name="CPU Usage (%)"
        />
        <Line 
          type="monotone" 
          dataKey="memoryUsage" 
          stroke="#818cf8" 
          strokeWidth={2} 
          dot={{ r: 3, fill: '#818cf8' }}
          name="Memory Usage (%)"
        />
      </LineChart>
    </ResponsiveContainer>
  );
}