import { defineConfig, loadEnv } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig(({ mode }) => {
  // Lees VITE_API_TARGET uit .env.local (staat niet in Git).
  const env = loadEnv(mode, process.cwd());
  return {
    plugins: [react()],
    server: {
      port: 5173,
      strictPort: true,
      // De browser praat alleen met Vite (zelfde origin). Vite stuurt /api door naar ASP.NET.
      // Daardoor zijn er geen CORS-instellingen nodig en werken de cookies gewoon.
      proxy: {
        "/api": {
          target: env.VITE_API_TARGET || "http://localhost:5132",
          changeOrigin: true,
          secure: false
        }
      }
    }
  };
});
