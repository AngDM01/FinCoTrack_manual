import { createApp } from 'vue'
import '../scss/styles.scss'
import router from './router/index'
import App from './App.vue'
import { createPinia } from 'pinia'

createApp(App).use(createPinia()).use(router).mount('#app')
