import { createApp } from 'vue'
import App from './App.vue'
import router from './router'

// 创建Vue实例 + 挂载路由
createApp(App)
  .use(router)
  .mount('#app')