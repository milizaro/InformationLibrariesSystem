import react from '@vitejs/plugin-react'
import { resolve } from 'node:path'
import { fileURLToPath } from 'node:url'
import { defineConfig } from 'vite'

const projectRoot = fileURLToPath(new URL('.', import.meta.url))

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      "/api": {
        target: "http://localhost:5000",
        changeOrigin: true,
      },
    },
  },
  build: {
    rollupOptions: {
      input: {
        main: resolve(projectRoot, 'index.html'),
        item: resolve(projectRoot, 'src/html/item.html'),
        about: resolve(projectRoot, 'src/html/about_project.html'),
        contacts: resolve(projectRoot, 'src/html/contacts.html'),
      },
    },
  },
})