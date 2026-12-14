import { fileURLToPath, URL } from 'node:url'
import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'

const variablesPath = fileURLToPath(
  new URL('./src/scss/variables.scss', import.meta.url)
).replace(/\\/g, '/')

export default defineConfig({
  devtools: {
    apply: 'serve',
  },
  plugins: [vue()],
  css: {
    preprocessorOptions: {
      scss: {
        additionalData: `@use "${variablesPath}" as *;`,
      },
    },
  },
})