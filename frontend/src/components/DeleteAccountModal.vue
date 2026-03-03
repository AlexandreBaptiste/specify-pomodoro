<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted, nextTick } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Loader2, AlertTriangle } from 'lucide-vue-next'

interface Emits {
  (e: 'close'): void
}

const emit = defineEmits<Emits>()

const router = useRouter()
const authStore = useAuthStore()

const pin = ref('')
const errorMessage = ref('')
const isDeleting = ref(false)
const isSuccess = ref(false)
const pinInput = ref<InstanceType<typeof Input> | null>(null)

const isPinValid = computed(() => /^\d{6}$/.test(pin.value))

// Lock body scroll and focus the PIN input when modal opens
onMounted(async () => {
  document.body.style.overflow = 'hidden'
  document.addEventListener('keydown', handleKeydown)
  await nextTick()
  const inputEl = pinInput.value?.$el?.querySelector('input') as HTMLInputElement | null
  inputEl?.focus()
})

onUnmounted(() => {
  document.body.style.overflow = ''
  document.removeEventListener('keydown', handleKeydown)
})

function handleKeydown(e: KeyboardEvent) {
  if (e.key === 'Escape' && !isDeleting.value) {
    emit('close')
  }
}

async function confirmDelete() {
  if (!isPinValid.value) return

  errorMessage.value = ''
  isDeleting.value = true

  try {
    const success = await authStore.deleteAccount(pin.value)

    if (success) {
      isSuccess.value = true
      setTimeout(() => {
        emit('close')
        router.push('/profile')
      }, 2000)
    } else {
      errorMessage.value = authStore.error || 'Invalid PIN.'
      pin.value = ''
    }
  } catch {
    errorMessage.value = 'An unexpected error occurred.'
    pin.value = ''
  } finally {
    isDeleting.value = false
  }
}

function close() {
  if (!isDeleting.value) {
    emit('close')
  }
}
</script>

<template>
  <!-- Backdrop -->
  <div class="fixed inset-0 z-50 flex items-center justify-center">
    <div
      class="fixed inset-0 bg-black/60 backdrop-blur-sm"
      @click="close"
    />

    <!-- Modal -->
    <div
      role="dialog"
      aria-modal="true"
      aria-labelledby="delete-account-title"
      class="relative z-10 w-full max-w-md mx-4 bg-gray-900 border border-white/20 rounded-xl p-6 shadow-2xl"
    >
      <!-- Success state -->
      <div v-if="isSuccess" class="text-center py-4">
        <p class="text-green-400 text-lg font-medium">
          ✓ Your account has been deleted.
        </p>
        <p class="text-white/60 text-sm mt-2">
          Redirecting...
        </p>
      </div>

      <!-- Confirmation form -->
      <template v-else>
        <div class="flex items-center gap-3 mb-4">
          <div class="flex items-center justify-center w-10 h-10 rounded-full bg-red-500/20">
            <AlertTriangle class="h-5 w-5 text-red-400" />
          </div>
          <h2 id="delete-account-title" class="text-xl font-bold text-white">
            Delete Account
          </h2>
        </div>

        <p class="text-white/70 text-sm mb-6">
          This action is irreversible. All your sessions and settings will be permanently deleted.
        </p>

        <!-- Error message -->
        <div
          v-if="errorMessage"
          class="mb-4 px-4 py-2 bg-red-500/20 border border-red-500/40 rounded-lg"
        >
          <p class="text-red-300 text-sm">{{ errorMessage }}</p>
        </div>

        <!-- PIN input -->
        <div class="mb-6">
          <label class="block text-white/80 text-sm font-medium mb-2">
            Enter your 6-digit PIN to confirm
          </label>
          <Input
            ref="pinInput"
            v-model="pin"
            type="password"
            inputmode="numeric"
            maxlength="6"
            placeholder="••••••"
            aria-label="6-digit PIN confirmation"
            class="bg-white/10 border-white/20 text-white placeholder:text-white/40 text-center text-lg tracking-widest"
            :disabled="isDeleting"
            @keyup.enter="confirmDelete"
          />
        </div>

        <!-- Actions -->
        <div class="flex gap-3 justify-end">
          <Button
            variant="outline"
            class="border-white/40 text-white hover:bg-white/20"
            :disabled="isDeleting"
            @click="close"
          >
            Cancel
          </Button>
          <Button
            class="bg-red-600 text-white hover:bg-red-700 disabled:opacity-50"
            :disabled="!isPinValid || isDeleting"
            @click="confirmDelete"
          >
            <Loader2 v-if="isDeleting" class="h-4 w-4 mr-2 animate-spin" />
            {{ isDeleting ? 'Deleting...' : 'Confirm Deletion' }}
          </Button>
        </div>
      </template>
    </div>
  </div>
</template>
