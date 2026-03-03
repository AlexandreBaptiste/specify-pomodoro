# Vue 3 Development Instructions - Pomodoro Timer Frontend

Instructions spécifiques pour le développement frontend en Vue 3 avec Composition API et TypeScript.

---

## Stack Technique

- **Vue** : 3.5+ (Composition API obligatoire)
- **Build Tool** : Vite 7+
- **TypeScript** : 5.9+
- **État** : Pinia 3+ (stores)
- **Routing** : Vue Router 4+
- **HTTP** : Axios
- **UI** : Tailwind CSS 4+ avec Radix Vue components
- **Linting** : ESLint + Prettier

---

## Conventions de Nommage

### Fichiers et Composants
```
src/
├── components/
│   ├── TimerDisplay.vue           # PascalCase pour composants
│   ├── SessionControls.vue
│   └── ui/
│       ├── button/
│       │   └── Button.vue         # Composants UI réutilisables
├── views/
│   ├── HomeView.vue               # Suffixe "View" pour pages
│   ├── ProfileView.vue
│   └── SettingsView.vue
├── stores/
│   ├── auth.ts                    # camelCase pour stores
│   ├── timer.ts
│   └── settings.ts
├── api/
│   ├── client.ts                  # Configuration axios
│   ├── auth.ts                    # Endpoints auth
│   └── sessions.ts                # Endpoints sessions
└── types/
    └── index.ts                   # Types TypeScript partagés
```

### TypeScript
```typescript
// Interfaces et Types : PascalCase
interface UserSettings {
  workDuration: number
  shortBreakDuration: number
  longBreakDuration: number
}

type SessionType = 'work' | 'shortBreak' | 'longBreak'

// Variables et fonctions : camelCase
const currentSession = ref<Session | null>(null)
const isTimerRunning = ref(false)

function startSession(duration: number): void {
  // ...
}

// Constantes : SCREAMING_SNAKE_CASE
const DEFAULT_WORK_DURATION = 25
const API_BASE_URL = import.meta.env.VITE_API_URL
```

---

## Composition API - Structure Recommandée

### Composant Standard avec `<script setup>`

```vue
<script setup lang="ts">
// 1. Imports
import { ref, computed, onMounted, watch } from 'vue'
import { useRouter } from 'vue-router'
import { useTimerStore } from '@/stores/timer'
import type { Session } from '@/types'

// 2. Props
interface Props {
  sessionId?: number
  autoStart?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  autoStart: false
})

// 3. Emits
interface Emits {
  sessionComplete: [sessionId: number]
  pause: []
  resume: []
}

const emit = defineEmits<Emits>()

// 4. Stores
const timerStore = useTimerStore()
const router = useRouter()

// 5. State (refs et reactive)
const remainingSeconds = ref(0)
const isPaused = ref(false)
const intervalId = ref<number | null>(null)

// 6. Computed
const formattedTime = computed(() => {
  const minutes = Math.floor(remainingSeconds.value / 60)
  const seconds = remainingSeconds.value % 60
  return `${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`
})

const progressPercentage = computed(() => {
  if (!timerStore.currentSession) return 0
  const total = timerStore.currentSession.durationMinutes * 60
  return ((total - remainingSeconds.value) / total) * 100
})

// 7. Methods
function startTimer(): void {
  if (intervalId.value) return
  
  intervalId.value = window.setInterval(() => {
    if (remainingSeconds.value > 0) {
      remainingSeconds.value--
    } else {
      completeSession()
    }
  }, 1000)
}

function pauseTimer(): void {
  if (intervalId.value) {
    clearInterval(intervalId.value)
    intervalId.value = null
    isPaused.value = true
    emit('pause')
  }
}

function resumeTimer(): void {
  isPaused.value = false
  startTimer()
  emit('resume')
}

function completeSession(): void {
  if (intervalId.value) {
    clearInterval(intervalId.value)
    intervalId.value = null
  }
  
  if (props.sessionId) {
    emit('sessionComplete', props.sessionId)
  }
}

// 8. Watchers
watch(() => timerStore.currentSession, (newSession) => {
  if (newSession) {
    remainingSeconds.value = newSession.durationMinutes * 60
    if (props.autoStart) {
      startTimer()
    }
  }
})

// 9. Lifecycle Hooks
onMounted(() => {
  if (props.sessionId) {
    // Charger session depuis API
    timerStore.loadSession(props.sessionId)
  }
})

onUnmounted(() => {
  // Cleanup interval
  if (intervalId.value) {
    clearInterval(intervalId.value)
  }
})
</script>

<template>
  <div class="timer-display">
    <div class="text-6xl font-bold text-center mb-8">
      {{ formattedTime }}
    </div>
    
    <div class="progress-bar mb-6">
      <div 
        class="progress-fill bg-blue-500 h-2 rounded-full transition-all"
        :style="{ width: `${progressPercentage}%` }"
      />
    </div>
    
    <div class="controls flex gap-4 justify-center">
      <button
        v-if="!isPaused && intervalId"
        @click="pauseTimer"
        class="btn btn-warning"
      >
        Pause
      </button>
      
      <button
        v-else-if="isPaused"
        @click="resumeTimer"
        class="btn btn-primary"
      >
        Reprendre
      </button>
      
      <button
        v-else
        @click="startTimer"
        class="btn btn-success"
      >
        Démarrer
      </button>
    </div>
  </div>
</template>

<style scoped>
.timer-display {
  @apply p-8 bg-white rounded-lg shadow-md;
}

.btn {
  @apply px-6 py-3 rounded-lg font-semibold transition-colors;
}

.btn-primary {
  @apply bg-blue-500 hover:bg-blue-600 text-white;
}

.btn-warning {
  @apply bg-yellow-500 hover:bg-yellow-600 text-white;
}

.btn-success {
  @apply bg-green-500 hover:bg-green-600 text-white;
}
</style>
```

---

## Pinia Stores

### Structure Standard

```typescript
// stores/timer.ts
import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import type { Session, SessionRequest } from '@/types'
import { createSession, getSessions } from '@/api/sessions'

export const useTimerStore = defineStore('timer', () => {
  // State
  const currentSession = ref<Session | null>(null)
  const sessions = ref<Session[]>([])
  const isLoading = ref(false)
  const error = ref<string | null>(null)

  // Getters (computed)
  const hasActiveSession = computed(() => currentSession.value !== null)
  
  const totalSessionsToday = computed(() => {
    const today = new Date().toDateString()
    return sessions.value.filter(s => 
      new Date(s.startTime).toDateString() === today
    ).length
  })

  const completedSessionsCount = computed(() => 
    sessions.value.filter(s => s.completed).length
  )

  // Actions
  async function startNewSession(request: SessionRequest): Promise<void> {
    isLoading.value = true
    error.value = null

    try {
      const session = await createSession(request)
      currentSession.value = session
      sessions.value.unshift(session)
    } catch (err) {
      error.value = err instanceof Error ? err.message : 'Erreur inconnue'
      throw err
    } finally {
      isLoading.value = false
    }
  }

  async function loadSessions(): Promise<void> {
    isLoading.value = true
    error.value = null

    try {
      sessions.value = await getSessions()
    } catch (err) {
      error.value = err instanceof Error ? err.message : 'Erreur inconnue'
      throw err
    } finally {
      isLoading.value = false
    }
  }

  function completeCurrentSession(): void {
    if (currentSession.value) {
      currentSession.value.completed = true
      currentSession.value.endTime = new Date().toISOString()
      currentSession.value = null
    }
  }

  function clearError(): void {
    error.value = null
  }

  // Reset (utile pour logout)
  function $reset(): void {
    currentSession.value = null
    sessions.value = []
    isLoading.value = false
    error.value = null
  }

  return {
    // State
    currentSession,
    sessions,
    isLoading,
    error,
    // Getters
    hasActiveSession,
    totalSessionsToday,
    completedSessionsCount,
    // Actions
    startNewSession,
    loadSessions,
    completeCurrentSession,
    clearError,
    $reset
  }
})
```

### Store Auth avec Persistance

```typescript
// stores/auth.ts
import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { login, register } from '@/api/auth'
import type { LoginRequest, RegisterRequest, AuthResponse } from '@/types'

export const useAuthStore = defineStore('auth', () => {
  // State persisté dans localStorage
  const token = ref<string | null>(localStorage.getItem('token'))
  const userId = ref<string | null>(localStorage.getItem('userId'))
  const username = ref<string | null>(localStorage.getItem('username'))

  // Getters
  const isAuthenticated = computed(() => !!token.value)

  // Actions
  async function loginUser(credentials: LoginRequest): Promise<void> {
    try {
      const response = await login(credentials)
      setAuthData(response)
    } catch (error) {
      clearAuthData()
      throw error
    }
  }

  async function registerUser(data: RegisterRequest): Promise<void> {
    try {
      const response = await register(data)
      setAuthData(response)
    } catch (error) {
      clearAuthData()
      throw error
    }
  }

  function logout(): void {
    clearAuthData()
  }

  function setAuthData(response: AuthResponse): void {
    token.value = response.token
    userId.value = response.userId
    username.value = response.username

    // Persister dans localStorage
    localStorage.setItem('token', response.token)
    localStorage.setItem('userId', response.userId)
    localStorage.setItem('username', response.username)
  }

  function clearAuthData(): void {
    token.value = null
    userId.value = null
    username.value = null

    localStorage.removeItem('token')
    localStorage.removeItem('userId')
    localStorage.removeItem('username')
  }

  return {
    token,
    userId,
    username,
    isAuthenticated,
    loginUser,
    registerUser,
    logout
  }
})
```

---

## API Client avec Axios

### Configuration Axios avec Intercepteurs

```typescript
// api/client.ts
import axios from 'axios'
import { useAuthStore } from '@/stores/auth'
import router from '@/router'

const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'http://localhost:5173/api',
  headers: {
    'Content-Type': 'application/json'
  }
})

// Request interceptor : ajouter JWT token
apiClient.interceptors.request.use(
  (config) => {
    const authStore = useAuthStore()
    if (authStore.token) {
      config.headers.Authorization = `Bearer ${authStore.token}`
    }
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)

// Response interceptor : gérer erreurs 401
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      const authStore = useAuthStore()
      authStore.logout()
      router.push('/login')
    }
    return Promise.reject(error)
  }
)

export default apiClient
```

### Modules API Typés

```typescript
// api/auth.ts
import apiClient from './client'
import type { LoginRequest, RegisterRequest, AuthResponse } from '@/types'

export async function login(credentials: LoginRequest): Promise<AuthResponse> {
  const response = await apiClient.post<AuthResponse>('/auth/login', credentials)
  return response.data
}

export async function register(data: RegisterRequest): Promise<AuthResponse> {
  const response = await apiClient.post<AuthResponse>('/auth/register', data)
  return response.data
}
```

```typescript
// api/sessions.ts
import apiClient from './client'
import type { Session, SessionRequest } from '@/types'

export async function getSessions(): Promise<Session[]> {
  const response = await apiClient.get<Session[]>('/sessions')
  return response.data
}

export async function createSession(request: SessionRequest): Promise<Session> {
  const response = await apiClient.post<Session>('/sessions', request)
  return response.data
}

export async function updateSession(id: number, data: Partial<Session>): Promise<Session> {
  const response = await apiClient.put<Session>(`/sessions/${id}`, data)
  return response.data
}

export async function deleteSession(id: number): Promise<void> {
  await apiClient.delete(`/sessions/${id}`)
}
```

---

## Vue Router

### Configuration avec Guards

```typescript
// router/index.ts
import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import HomeView from '@/views/HomeView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView,
      meta: { requiresAuth: true }
    },
    {
      path: '/login',
      name: 'login',
      component: () => import('@/views/LoginView.vue')
    },
    {
      path: '/register',
      name: 'register',
      component: () => import('@/views/RegisterView.vue')
    },
    {
      path: '/profile',
      name: 'profile',
      component: () => import('@/views/ProfileView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/settings',
      name: 'settings',
      component: () => import('@/views/SettingsView.vue'),
      meta: { requiresAuth: true }
    }
  ]
})

// Navigation guard : vérifier authentification
router.beforeEach((to, from, next) => {
  const authStore = useAuthStore()
  
  if (to.meta.requiresAuth && !authStore.isAuthenticated) {
    next({ name: 'login', query: { redirect: to.fullPath } })
  } else if ((to.name === 'login' || to.name === 'register') && authStore.isAuthenticated) {
    next({ name: 'home' })
  } else {
    next()
  }
})

export default router
```

---

## Types TypeScript

```typescript
// types/index.ts

// API Responses
export interface AuthResponse {
  token: string
  userId: string
  username: string
}

export interface Session {
  id: number
  userId: string
  sessionType: SessionType
  durationMinutes: number
  startTime: string
  endTime?: string
  completed: boolean
}

export interface UserSettings {
  userId: string
  workDuration: number
  shortBreakDuration: number
  longBreakDuration: number
  autoStartBreaks: boolean
  autoStartPomodoros: boolean
  longBreakInterval: number
}

// API Requests
export interface LoginRequest {
  username: string
  pin: string
}

export interface RegisterRequest {
  username: string
  pin: string
}

export interface SessionRequest {
  sessionType: SessionType
  durationMinutes: number
}

export interface SettingsRequest {
  workDuration: number
  shortBreakDuration: number
  longBreakDuration: number
  autoStartBreaks: boolean
  autoStartPomodoros: boolean
  longBreakInterval: number
}

// Enums
export type SessionType = 'work' | 'shortBreak' | 'longBreak'

// Form Models
export interface LoginForm {
  username: string
  pin: string
}

export interface RegisterForm {
  username: string
  pin: string
  confirmPin: string
}
```

---

## Tailwind CSS - Best Practices

### Classes Utilitaires dans Templates

```vue
<template>
  <!-- Layout -->
  <div class="container mx-auto px-4 py-8">
    <!-- Card -->
    <div class="bg-white rounded-lg shadow-md p-6">
      <!-- Titre -->
      <h1 class="text-3xl font-bold text-gray-900 mb-4">
        Pomodoro Timer
      </h1>
      
      <!-- Boutons -->
      <div class="flex gap-4">
        <button class="px-6 py-3 bg-blue-500 hover:bg-blue-600 text-white font-semibold rounded-lg transition-colors focus:ring-2 focus:ring-blue-500 focus:outline-none">
          Démarrer
        </button>
        
        <button class="px-6 py-3 bg-gray-200 hover:bg-gray-300 text-gray-800 font-semibold rounded-lg transition-colors">
          Annuler
        </button>
      </div>
      
      <!-- Responsive -->
      <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 mt-6">
        <div class="p-4 bg-gray-50 rounded">Session 1</div>
        <div class="p-4 bg-gray-50 rounded">Session 2</div>
        <div class="p-4 bg-gray-50 rounded">Session 3</div>
      </div>
    </div>
  </div>
</template>
```

### Composants avec @apply (si nécessaire)

```vue
<style scoped>
.btn {
  @apply px-6 py-3 font-semibold rounded-lg transition-colors focus:outline-none focus:ring-2;
}

.btn-primary {
  @apply bg-blue-500 hover:bg-blue-600 text-white focus:ring-blue-500;
}

.btn-secondary {
  @apply bg-gray-200 hover:bg-gray-300 text-gray-800 focus:ring-gray-400;
}

.card {
  @apply bg-white rounded-lg shadow-md p-6;
}
</style>
```

---

## Validation de Formulaires

### Validation PIN à 6 Chiffres

```vue
<script setup lang="ts">
import { ref, computed } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { useRouter } from 'vue-router'

const authStore = useAuthStore()
const router = useRouter()

const username = ref('')
const pin = ref('')
const error = ref<string | null>(null)
const isLoading = ref(false)

// Validation PIN : exactement 6 chiffres
const isPinValid = computed(() => /^\d{6}$/.test(pin.value))

const canSubmit = computed(() => 
  username.value.trim().length > 0 && isPinValid.value && !isLoading.value
)

async function handleLogin(): Promise<void> {
  if (!canSubmit.value) return

  error.value = null
  isLoading.value = true

  try {
    await authStore.loginUser({
      username: username.value.trim(),
      pin: pin.value
    })
    router.push('/')
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Erreur de connexion'
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <form @submit.prevent="handleLogin" class="space-y-4">
    <!-- Username -->
    <div>
      <label for="username" class="block text-sm font-medium text-gray-700 mb-1">
        Nom d'utilisateur
      </label>
      <input
        id="username"
        v-model="username"
        type="text"
        required
        class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
      />
    </div>

    <!-- PIN -->
    <div>
      <label for="pin" class="block text-sm font-medium text-gray-700 mb-1">
        Code PIN (6 chiffres)
      </label>
      <input
        id="pin"
        v-model="pin"
        type="password"
        inputmode="numeric"
        maxlength="6"
        pattern="\d{6}"
        required
        class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
        :class="{ 'border-red-500': pin.length > 0 && !isPinValid }"
      />
      <p v-if="pin.length > 0 && !isPinValid" class="text-sm text-red-600 mt-1">
        Le PIN doit contenir exactement 6 chiffres
      </p>
    </div>

    <!-- Erreur -->
    <div v-if="error" class="p-3 bg-red-50 border border-red-200 rounded-lg">
      <p class="text-sm text-red-600">{{ error }}</p>
    </div>

    <!-- Submit -->
    <button
      type="submit"
      :disabled="!canSubmit"
      class="w-full px-6 py-3 bg-blue-500 hover:bg-blue-600 disabled:bg-gray-300 disabled:cursor-not-allowed text-white font-semibold rounded-lg transition-colors"
    >
      <span v-if="isLoading">Connexion...</span>
      <span v-else>Se connecter</span>
    </button>
  </form>
</template>
```

---

## Tests avec Vitest

### Test de Composant

```typescript
// components/__tests__/TimerDisplay.spec.ts
import { describe, it, expect, vi, beforeEach } from 'vitest'
import { mount } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import TimerDisplay from '../TimerDisplay.vue'

describe('TimerDisplay', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
  })

  it('affiche le temps formaté correctement', () => {
    const wrapper = mount(TimerDisplay, {
      props: {
        sessionId: 1
      }
    })

    // Vérifier rendu initial
    expect(wrapper.find('.text-6xl').text()).toMatch(/\d{2}:\d{2}/)
  })

  it('émet événement pause quand bouton cliqué', async () => {
    const wrapper = mount(TimerDisplay, {
      props: {
        sessionId: 1
      }
    })

    // Démarrer timer d'abord
    await wrapper.find('.btn-success').trigger('click')
    
    // Cliquer pause
    await wrapper.find('.btn-warning').trigger('click')

    expect(wrapper.emitted('pause')).toBeTruthy()
  })
})
```

### Test de Store

```typescript
// stores/__tests__/timer.spec.ts
import { describe, it, expect, beforeEach, vi } from 'vitest'
import { setActivePinia, createPinia } from 'pinia'
import { useTimerStore } from '../timer'
import * as sessionsApi from '@/api/sessions'

vi.mock('@/api/sessions')

describe('Timer Store', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
  })

  it('démarre une nouvelle session', async () => {
    const store = useTimerStore()
    const mockSession = {
      id: 1,
      userId: 'user-123',
      sessionType: 'work',
      durationMinutes: 25,
      startTime: new Date().toISOString(),
      completed: false
    }

    vi.mocked(sessionsApi.createSession).mockResolvedValue(mockSession)

    await store.startNewSession({
      sessionType: 'work',
      durationMinutes: 25
    })

    expect(store.currentSession).toEqual(mockSession)
    expect(store.sessions).toHaveLength(1)
  })

  it('compte correctement les sessions complétées', () => {
    const store = useTimerStore()
    store.sessions = [
      { id: 1, completed: true } as any,
      { id: 2, completed: false } as any,
      { id: 3, completed: true } as any
    ]

    expect(store.completedSessionsCount).toBe(2)
  })
})
```

---

## Performance

### Optimisations Vue

```vue
<script setup lang="ts">
import { ref, computed, watchEffect } from 'vue'

// ✅ BON : computed pour valeurs dérivées
const displayText = computed(() => `${count.value} sessions`)

// ❌ MAUVAIS : méthode appelée à chaque render
function getDisplayText() {
  return `${count.value} sessions`
}

// ✅ BON : v-memo pour listes longues
const sessions = ref([/* ... */])
</script>

<template>
  <!-- Optimiser re-renders avec v-memo -->
  <div v-for="session in sessions" :key="session.id" v-memo="[session.completed]">
    {{ session.name }}
  </div>
</template>
```

### Lazy Loading Routes

```typescript
// ✅ BON : Import dynamique pour code-splitting
const routes = [
  {
    path: '/profile',
    component: () => import('@/views/ProfileView.vue')
  }
]

// ❌ MAUVAIS : Import statique (bundle unique)
import ProfileView from '@/views/ProfileView.vue'
const routes = [
  {
    path: '/profile',
    component: ProfileView
  }
]
```

---

## Résumé des Règles Vue

1. **✅ TOUJOURS Composition API** - `<script setup lang="ts">` obligatoire
2. **✅ TOUJOURS TypeScript** - Typer props, emits, refs, computed
3. **✅ TOUJOURS Pinia** - Pas de Vuex, utiliser Pinia pour état global
4. **✅ TOUJOURS validation PIN** - Regex `^\d{6}$` côté frontend
5. **✅ TOUJOURS async/await** - Pour appels API
6. **✅ TOUJOURS computed** - Pour valeurs dérivées, pas de méthodes
7. **✅ TOUJOURS cleanup** - `onUnmounted` pour intervals, listeners
8. **✅ TOUJOURS Tailwind** - Classes utilitaires, éviter CSS custom si possible
9. **❌ JAMAIS Options API** - Toujours Composition API
10. **❌ JAMAIS any** - Typer explicitement tout en TypeScript
