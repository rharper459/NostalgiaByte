<script setup>
import { reactive, watch } from 'vue'
import FormField from '../molecule/FormField.vue'
import FormActions from '../molecule/FormActions.vue'

const props = defineProps({
  modelValue: {
    type: Object,
    required: true,
  },
  consoles: {
    type: Array,
    default: () => [],
  },
  serverErrors: { type: Object, default: () => ({}) },
  loading: {
    type: Boolean,
    default: false,
  },
  mode: {
    type: String,
    default: 'create',
  },
})

const emit = defineEmits(['submit', 'cancel', 'clear-server-errors'])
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
  <form class="resource-form" novalidate @submit.prevent="submitForm" @input="emit('clear-server-errors')" @change="emit('clear-server-errors')">
    <div class="resource-form__grid">
      <FormField label="MANUFACTURER NAME *" :error="errors.name || serverErrors.name">
        <input v-model="form.name" class="pixel-input" maxlength="100" required>
      </FormField>

      <FormField label="COUNTRY OF ORIGIN *" :error="errors.countryofOrigin || serverErrors.countryofOrigin">
        <input v-model="form.countryofOrigin" class="pixel-input" maxlength="100" required>
      </FormField>

      <FormField label="FOUNDED DATE *" :error="errors.foundedDate || serverErrors.foundedDate">
        <input v-model="form.foundedDate" class="pixel-input" type="date" required>
      </FormField>

      <FormField label="NO LONGER ACTIVE DATE" :error="errors.noLongerActiveDate || serverErrors.noLongerActiveDate">
        <input v-model="form.noLongerActiveDate" class="pixel-input" type="date">
      </FormField>
    </div>

    <FormActions :loading="loading" :mode="mode" @cancel="emit('cancel')" />
  </form>
</template>
