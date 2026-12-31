import react from "@vitejs/plugin-react";
import { defineConfig } from "vite";

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      "/api": {
        target: "https://localhost:7002",
        changeOrigin: true,
        secure: false,
      },
      "/hubs": {
        target: "https://localhost:7002",
        changeOrigin: true,
        secure: false,
        ws: true,
      },
    },
  },
});
