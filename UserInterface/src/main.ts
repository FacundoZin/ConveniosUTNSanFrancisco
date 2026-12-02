import { createPinia } from 'pinia'
import { createApp } from 'vue'

import './Assets/Global.css'
import Toast, { POSITION } from 'vue-toastification'
import 'vue-toastification/dist/index.css'
import App from './App.vue'
import router from './router'
import { setupAxiosInterceptors } from './Services/axiosSetup'

import 'bootstrap/dist/css/bootstrap.min.css'
import 'bootstrap'
import 'bootstrap-icons/font/bootstrap-icons.css'
import './Styles/toast.css'

setupAxiosInterceptors()

const app = createApp(App)

app.use(createPinia())
app.use(router)
app.use(Toast, {
  maxToasts: 1,
  position: POSITION.BOTTOM_RIGHT,
  transition: 'Vue-Toastification__fade',
})
app.mount('#app')
