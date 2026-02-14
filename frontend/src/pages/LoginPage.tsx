import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";
import { useAuth } from "../auth/useAuth";

export default function LoginPage() {
  const navigate = useNavigate();
  const { login } = useAuth();

  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [isLoading, setIsLoading] = useState(false);

  // Add this to your DashboardPage.tsx useEffect, before SignalR
useEffect(() => {
  fetch('http://localhost:5273/api/test/ping')
    .then(r => r.json())
    .then(data => console.log('✅ API Test:', data))
    .catch(err => console.error('❌ API Test Failed:', err));
}, []);

  const handleLogin = async (e: any) => {
    e.preventDefault(); // Prevent form submission from refreshing the page
    
    if (!username || !password) {
      alert("Please enter both username and password");
      return;
    }

    setIsLoading(true);

    try {
      const res = await api.post("/auth/login", {
        username,
        password
      });

      const token = res.data.token;
      login(token);
      navigate("/");
    } catch (err) {
      console.error(err);
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div style={{
      minHeight: "100vh",
      width: "100%",
      display: "flex",
      alignItems: "center",
      justifyContent: "center",
      backgroundColor: "#f5f5f5"
    }}>
      <div style={{
        backgroundColor: "white",
        padding: "40px",
        borderRadius: "8px",
        boxShadow: "0 2px 10px rgba(0,0,0,0.1)",
        width: "100%",
        maxWidth: "400px",
        margin: "0 20px" // Added margin for small screens
      }}>
        <h2 style={{
          margin: "0 0 24px 0",
          textAlign: "center",
          color: "#333",
          fontSize: "28px"
        }}>
          Login
        </h2>

        <form onSubmit={handleLogin} style={{ width: "100%" }}>
          <div style={{ 
            marginBottom: "16px",
            width: "100%"
          }}>
            <input
              type="text"
              placeholder="Username"
              value={username}
              onChange={e => setUsername(e.target.value)}
              disabled={isLoading}
              style={{
                width: "100%",
                padding: "12px",
                fontSize: "16px",
                border: "1px solid #ddd",
                borderRadius: "4px",
                boxSizing: "border-box",
                transition: "border-color 0.3s",
                outline: "none",
                ...(isLoading && {
                  backgroundColor: "#f5f5f5",
                  cursor: "not-allowed",
                  opacity: 0.7
                })
              }}
              onFocus={(e) => e.target.style.borderColor = "#007bff"}
              onBlur={(e) => e.target.style.borderColor = "#ddd"}
            />
          </div>

          <div style={{ 
            marginBottom: "24px",
            width: "100%"
          }}>
            <input
              type="password"
              placeholder="Password"
              value={password}
              onChange={e => setPassword(e.target.value)}
              disabled={isLoading}
              style={{
                width: "100%",
                padding: "12px",
                fontSize: "16px",
                border: "1px solid #ddd",
                borderRadius: "4px",
                boxSizing: "border-box",
                transition: "border-color 0.3s",
                outline: "none",
                ...(isLoading && {
                  backgroundColor: "#f5f5f5",
                  cursor: "not-allowed",
                  opacity: 0.7
                })
              }}
              onFocus={(e) => e.target.style.borderColor = "#007bff"}
              onBlur={(e) => e.target.style.borderColor = "#ddd"}
            />
          </div>

          <button
            type="submit"
            disabled={isLoading}
            style={{
              width: "100%",
              padding: "12px",
              fontSize: "16px",
              fontWeight: "500",
              color: "white",
              backgroundColor: isLoading ? "#6c757d" : "#007bff",
              border: "none",
              borderRadius: "4px",
              cursor: isLoading ? "not-allowed" : "pointer",
              transition: "background-color 0.3s",
              opacity: isLoading ? 0.7 : 1
            }}
          >
            {isLoading ? "Logging in..." : "Login"}
          </button>
        </form>
      </div>
    </div>
  );
}