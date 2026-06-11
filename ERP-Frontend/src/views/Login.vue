<template>
  <div class="login-container">
    <h2>ERP 系统登录</h2>
    <div class="form-group">
      <label>用户名：</label>
      <input v-model="username" type="text" />
    </div>
    <div class="form-group">
      <label>密码：</label>
      <input v-model="password" type="password" />
    </div>
    <button @click="handleLogin">登录</button>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import request from '../utils/request'

const username = ref('admin')
const password = ref('admin123')
const router = useRouter()

const handleLogin = async () => {
  try {
    const res = await request.post('/auth/login', {
      username: username.value,
      password: password.value
    })
	console.log(res)
    localStorage.setItem('token', res.token)
    router.push('/users')
  } catch (err) {
    alert('登录失败：' + err.response?.data?.message)
  }
}
</script>
