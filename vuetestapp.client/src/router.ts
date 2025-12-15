import { createRouter, createWebHistory } from 'vue-router'

import HomeView from './components/HomeView.vue'
import CreateView from './components/CreateView.vue'

const routes = [
    { path: '/', component: HomeView },
    { path: '/create', component: CreateView },
]

const router = createRouter({
    history: createWebHistory(),
    routes,
})

export default router
