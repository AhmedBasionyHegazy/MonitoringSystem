import * as signalR from "@microsoft/signalr";

class SignalRService {
  private connection: signalR.HubConnection;
  private isStarting: boolean = false;

  constructor() {
    this.connection = new signalR.HubConnectionBuilder()
      .withUrl("http://localhost:5273/metricsHub", {
        skipNegotiation: true,
        transport: signalR.HttpTransportType.WebSockets
      })
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Information)
      .build();

    this.connection.onreconnecting((error) => {
      console.warn("🔄 Reconnecting...", error?.message);
    });

    this.connection.onreconnected((connectionId) => {
      console.log("✅ Reconnected! ID:", connectionId);
    });

    this.connection.onclose((error) => {
      console.error("❌ Connection Closed:", error?.message);
      this.isStarting = false;
    });
  }

  async start() {
    // Prevent multiple simultaneous start attempts
    if (this.isStarting) {
      console.log("⏳ Connection start already in progress...");
      return;
    }

    if (this.connection.state === signalR.HubConnectionState.Connected) {
      console.log("✅ Already connected");
      return;
    }

    if (this.connection.state === signalR.HubConnectionState.Disconnected) {
      this.isStarting = true;
      try {
        await this.connection.start();
        console.log("✅ SignalR Connected! ID:", this.connection.connectionId);
      } catch (err: any) {
        console.error("❌ Connection Failed:", err.message);
        throw err;
      } finally {
        this.isStarting = false;
      }
    }
  }

  async stop() {
    if (this.connection.state !== signalR.HubConnectionState.Disconnected) {
      await this.connection.stop();
      console.log("🔌 Disconnected");
    }
  }

  onMetric(callback: (metric: any) => void) {
    this.connection.on("ReceiveMetric", (metric) => {
      callback(metric);
    });
  }
}

export default new SignalRService();