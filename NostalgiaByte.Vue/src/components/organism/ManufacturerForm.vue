<script setup>
import { reactive, watch } from 'vue'
import { dateInputValue } from '../../utils/dates'
import PixelInput from '../atom/PixelInput.vue'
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
  countryOfOrigin: '',
  foundedDate: '',
  noLongerActiveDate: '',
})
const errors = reactive({})

function syncForm(value) {
  Object.assign(form, {
    name: value.name ?? '',
    countryOfOrigin: value.countryOfOrigin ?? '',
    foundedDate: dateInputValue(value.foundedDate),
    noLongerActiveDate: dateInputValue(value.noLongerActiveDate),
  })
}

watch(() => props.modelValue, syncForm, { immediate: true, deep: true })

function validate() {
  Object.keys(errors).forEach((key) => delete errors[key])

  if (!form.name.trim()) errors.name = 'MANUFACTURER NAME IS REQUIRED.'
  if (form.name.trim().length > 100) errors.name = 'MANUFACTURER NAME IS TOO LONG.'
  if (!form.countryOfOrigin.trim()) errors.countryOfOrigin = 'COUNTRY OF ORIGIN IS REQUIRED.'
  if (form.countryOfOrigin.trim().length > 100) errors.countryOfOrigin = 'COUNTRY OF ORIGIN IS TOO LONG.'
  if (!form.foundedDate) errors.foundedDate = 'FOUNDING DATE IS REQUIRED.'
  if (form.foundedDate && props.consoles.some((console) =>
    Number(console.manufacturerId) === Number(props.modelValue.id) &&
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
    countryOfOrigin: form.countryOfOrigin.trim(),
    foundedDate: form.foundedDate,
    noLongerActiveDate: form.noLongerActiveDate || null,
  })
}
</script>

<template>
  <form class="resource-form" novalidate @submit.prevent="submitForm" @input="emit('clear-server-errors')" @change="emit('clear-server-errors')">
    <div class="resource-form__grid">
      <FormField label="MANUFACTURER NAME *" :error="errors.name || serverErrors.name">
        <PixelInput id="manufacturer-name" v-model="form.name" maxlength="100" required />
      </FormField>

      <FormField label="COUNTRY OF ORIGIN *" :error="errors.countryOfOrigin || serverErrors.countryOfOrigin">
        <PixelInput id="manufacturer-country" v-model="form.countryOfOrigin" maxlength="100" required />
      </FormField>

      <FormField label="FOUNDED DATE *" :error="errors.foundedDate || serverErrors.foundedDate">
        <PixelInput id="manufacturer-founded-date" v-model="form.foundedDate" type="date" required />
      </FormField>

      <FormField label="NO LONGER ACTIVE DATE" :error="errors.noLongerActiveDate || serverErrors.noLongerActiveDate">
        <PixelInput id="manufacturer-closed-date" v-model="form.noLongerActiveDate" type="date" />
      </FormField>
    </div>

    <FormActions :loading="loading" :mode="mode" @cancel="emit('cancel')" />
  </form>
</template>
