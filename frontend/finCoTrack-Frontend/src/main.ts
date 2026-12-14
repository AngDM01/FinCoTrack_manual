import { createApp } from 'vue'
import './scss/styles.scss'
import router from './app/router/index.ts'
import App from './App.vue'

createApp(App).use(router).mount('#app')
