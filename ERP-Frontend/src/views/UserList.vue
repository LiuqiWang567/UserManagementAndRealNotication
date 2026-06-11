<template>
  <div>
    <h2>用户列表</h2>
    <table border="1">
      <thead>
        <tr>
          <th>ID</th>
          <th>用户名</th>
          <th>角色</th>
          <th>创建时间</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="user in users" :key="user.id">
          <td>{{ user.id }}</td>
          <td>{{ user.username }}</td>
          <td>{{ user.role }}</td>
          <td>{{ user.createdAt }}</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import request from '../utils/request'

const users = ref([])

const fetchUsers = async () => {
  try {
    const res = await request.get('/users')
    console.log('拿到的用户数据：', res)
    // 关键修正：直接把 res 赋值给 users.value，不要 res.data
    users.value = res
  } catch (err) {
    console.error('获取用户列表失败', err)
  }
}

onMounted(() => {
  fetchUsers()
})
</script>
