<script setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'
import PixelButton from '../components/atom/PixelButton.vue'
import PixelInput from '../components/atom/PixelInput.vue'
import { useAuthStore } from '../stores/authStore'

const authStore = useAuthStore()
const route = useRoute()
const router = useRouter()
const email = ref('')
const password = ref('')
const validationError = ref('')

async function submit() {
  validationError.value = ''

  if (!email.value || !password.value) {
    validationError.value = 'EMAIL AND PASSWORD ARE REQUIRED.'
    return
  }

  try {
    await authStore.login({ email: email.value, password: password.value })
    const redirect = typeof route.query.redirect === 'string'
      ? route.query.redirect
      : '/consoles'
    await router.replace(redirect)
  } catch {
    validationError.value = authStore.error ?? 'LOGIN FAILED.'
  }
}
</script>

<template>
  <div class="screen-frame login-screen">
    <ArcadeHeading
      label="EDITOR ACCESS"
      title="INSERT CREDENTIALS"
      tone="cyan"
      description="Sign in to manage the console archive."
    />

    <form class="resource-form login-form" @submit.prevent="submit">
      <label class="resource-form__field">
        <span>EMAIL</span>
        <PixelInput
          id="login-email"
          v-model="email"
          type="email"
          placeholder="EDITOR@EXAMPLE.COM"
        />
      </label>

      <label class="resource-form__field">
        <span>PASSWORD</span>
        <PixelInput
          id="login-password"
          v-model="password"
          type="password"
          placeholder="********"
        />
      </label>

      <div v-if="validationError || authStore.error" class="form-error" role="alert">
        {{ validationError || authStore.error }}
      </div>

      <div class="resource-form__actions">
        <PixelButton type="submit" variant="primary" :disabled="authStore.loading">
          {{ authStore.loading ? 'CONNECTING...' : 'START SESSION' }}
        </PixelButton>
        <PixelButton to="/" variant="secondary">CANCEL</PixelButton>
      </div>
    </form>
  </div>
</template>