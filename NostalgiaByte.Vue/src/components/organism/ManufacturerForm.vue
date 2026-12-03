<script setup>
import { reactive, watch } from 'vue'
import PixelButton from '../atom/PixelButton.vue'

const props = defineProps({
  modelValue: {
    type: Object,
    required: true,
  },
  consoles: {
    type: Array,
    default: () => [],
  },
  loading: {
    type: Boolean,
    default: false,
  },
  mode: {
    type: String,
    default: 'create',
  },
})

const emit = defineEmits(['submit', 'cancel'])
const form = reactive({
  name: '',
  countryofOrigin: '',
  foundedDate: '',
  noLongerActiveDate: '',
})
const errors = reactive({})

function dateInputValue(value) {
  return value ? String(value).slice(0, 10) : ''
}

function syncForm(value) {
  Object.assign(form, {
    name: value.name ?? '',
    countryofOrigin: value.countryofOrigin ?? '',
    foundedDate: dateInputValue(value.foundedDate),
    noLongerActiveDate: dateInputValue(value.noLongerActiveDate),
  })
}

watch(() => props.modelValue, syncForm, { immediate: true, deep: true })

function validate() {
  Object.keys(errors).forEach((key) => delete errors[key])

  if (!form.name.trim()) errors.name = 'MANUFACTURER NAME IS REQUIRED.'
  if (form.name.trim().length > 100) errors.name = 'MANUFACTURER NAME IS TOO LONG.'
  if (!form.countryofOrigin.trim()) errors.countryofOrigin = 'COUNTRY OF ORIGIN IS REQUIRED.'
  if (form.countryofOrigin.trim().length > 100) errors.countryofOrigin = 'COUNTRY OF ORIGIN IS TOO LONG.'
  if (!form.foundedDate) errors.foundedDate = 'FOUNDING DATE IS REQUIRED.'
  if (form.foundedDate && props.consoles.some((console) =>
    Number(console.manufacturerID) === Number(props.modelValue.id) &&
    dateInputValue(console.releaseDate) < form.foundedDate)) {
    errors.foundedDate = 'FOUNDING DATE CANNOT BE AFTER AN EXISTING CONSOLE RELEASE.'
  }
  if (form.foundedDate && form.noLongerActiveDate && form.noLongerActiveDate < form.foundedDate) {
    errors.noLongerActiveDate = 'CLOSURE DATE CANNOT BE BEFORE THE FOUNDING DATE.'
  }

  return Object.keys(errors).length === 0
}

function submitForm() {
  if (!validate()) return

  emit('submit', {
    name: form.name.trim(),
    countryofOrigin: form.countryofOrigin.trim(),
    foundedDate: form.foundedDate,
    noLongerActiveDate: form.noLongerActiveDate || null,
  })
}
</script>

<template>
  <form class="resource-form" @submit.prevent="submitForm">
    <div class="resource-form__grid">
      <label class="resource-form__field">
        <span>MANUFACTURER NAME *</span>
        <input v-model="form.name" class="pixel-input" maxlength="100" required>
        <small v-if="errors.name" class="field-error">{{ errors.name }}</small>
      </label>

      <label class="resource-form__field">
        <span>COUNTRY OF ORIGIN *</span>
        <input v-model="form.countryofOrigin" class="pixel-input" maxlength="100" required>
        <small v-if="errors.countryofOrigin" class="field-error">{{ errors.countryofOrigin }}</small>
      </label>

      <label class="resource-form__field">
        <span>FOUNDED DATE *</span>
        <input v-model="form.foundedDate" class="pixel-input" type="date" required>
        <small v-if="errors.foundedDate" class="field-error">{{ errors.foundedDate }}</small>
      </label>

      <label class="resource-form__field">
        <span>NO LONGER ACTIVE DATE</span>
        <input v-model="form.noLongerActiveDate" class="pixel-input" type="date">
        <small v-if="errors.noLongerActiveDate" class="field-error">{{ errors.noLongerActiveDate }}</small>
      </label>
    </div>

    <div class="resource-form__actions">
      <PixelButton type="submit" variant="primary" :disabled="loading">
        {{ loading ? 'SAVING...' : mode === 'edit' ? 'UPDATE RECORD' : 'ADD RECORD' }}
      </PixelButton>
      <PixelButton type="button" variant="secondary" :disabled="loading" @click="emit('cancel')">
        CANCEL
      </PixelButton>
    </div>
  </form>
</template>
