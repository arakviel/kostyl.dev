import react from "@vitejs/plugin-react";
import { defineConfig } from "vite";

// у розробці запити до API проксіюються на бекенд
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: { "/tasks": "http://localhost:5197", "/projects": "http://localhost:5197" },
  },
});
