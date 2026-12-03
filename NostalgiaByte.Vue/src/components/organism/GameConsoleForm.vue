<script setup>
import { reactive, watch } from 'vue'
import PixelButton from '../atom/PixelButton.vue'

const props = defineProps({
  modelValue: {
    type: Object,
    required: true,
  },
  manufacturers: {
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
  manufacturerID: '',
  releaseDate: '',
  consoleGeneration: 1,
  unitsSold: 0,
  description: '',
  discontinuedDate: '',
})
const errors = reactive({})

function dateInputValue(value) {
  return value ? String(value).slice(0, 10) : ''
}

function syncForm(value) {
  Object.assign(form, {
    name: value.name ?? '',
    manufacturerID: value.manufacturerID ?? '',
    releaseDate: dateInputValue(value.releaseDate),
    consoleGeneration: value.consoleGeneration ?? 1,
    unitsSold: value.unitsSold ?? 0,
    description: value.description ?? '',
    discontinuedDate: dateInputValue(value.discontinuedDate),
  })
}

watch(() => props.modelValue, syncForm, { immediate: true, deep: true })

function validate() {
  Object.keys(errors).forEach((key) => delete errors[key])

  if (!form.name.trim()) errors.name = 'CONSOLE NAME IS REQUIRED.'
  if (form.name.trim().length > 100) errors.name = 'CONSOLE NAME IS TOO LONG.'
  if (!Number(form.manufacturerID)) errors.manufacturerID = 'SELECT A MANUFACTURER.'
  if (!form.releaseDate) errors.releaseDate = 'RELEASE DATE IS REQUIRED.'
  const manufacturer = props.manufacturers.find((item) => item.id === Number(form.manufacturerID))
  if (form.releaseDate && manufacturer?.foundedDate && form.releaseDate < dateInputValue(manufacturer.foundedDate)) {
    errors.releaseDate = 'RELEASE DATE CANNOT BE BEFORE THE MANUFACTURER WAS FOUNDED.'
  }
  if (form.releaseDate && form.discontinuedDate && form.discontinuedDate < form.releaseDate) {
    errors.discontinuedDate = 'DISCONTINUATION DATE CANNOT BE BEFORE THE RELEASE DATE.'
  }
  if (!Number.isInteger(Number(form.consoleGeneration)) || Number(form.consoleGeneration) < 1) {
    errors.consoleGeneration = 'GENERATION MUST BE 1 OR HIGHER.'
  }
  if (!Number.isInteger(Number(form.unitsSold)) || Number(form.unitsSold) < 0) {
    errors.unitsSold = 'UNITS SOLD CANNOT BE NEGATIVE.'
  }
  if (form.description.length > 1000) errors.description = 'DESCRIPTION IS TOO LONG.'

  return Object.keys(errors).length === 0
}

function submitForm() {
  if (!validate()) return

  emit('submit', {
    name: form.name.trim(),
    manufacturerID: Number(form.manufacturerID),
    releaseDate: form.releaseDate,
    consoleGeneration: Number(form.consoleGeneration),
    unitsSold: Number(form.unitsSold),
    description: form.description.trim() || null,
    discontinuedDate: form.discontinuedDate || null,
  })
}
</script>

<template>
  <form class="resource-form" @submit.prevent="submitForm">
    <div class="resource-form__grid">
      <label class="resource-form__field resource-form__field--wide">
        <span>CONSOLE NAME *</span>
        <input v-model="form.name" class="pixel-input" maxlength="100" required>
        <small v-if="errors.name" class="field-error">{{ errors.name }}</small>
      </label>

      <label class="resource-form__field">
        <span>MANUFACTURER *</span>
        <select v-model="form.manufacturerID" class="pixel-input" required>
          <option value="" disabled>SELECT MAKER</option>
          <option v-for="manufacturer in manufacturers" :key="manufacturer.id" :value="manufacturer.id">
            {{ manufacturer.name }}
          </option>
        </select>
        <small v-if="errors.manufacturerID" class="field-error">{{ errors.manufacturerID }}</small>
      </label>

      <label class="resource-form__field">
        <span>RELEASE DATE *</span>
        <input v-model="form.releaseDate" class="pixel-input" type="date" required>
        <small v-if="errors.releaseDate" class="field-error">{{ errors.releaseDate }}</small>
      </label>

      <label class="resource-form__field">
        <span>CONSOLE GENERATION *</span>
        <input v-model.number="form.consoleGeneration" class="pixel-input" type="number" min="1" required>
        <small v-if="errors.consoleGeneration" class="field-error">{{ errors.consoleGeneration }}</small>
      </label>

      <label class="resource-form__field">
        <span>UNITS SOLD *</span>
        <input v-model.number="form.unitsSold" class="pixel-input" type="number" min="0" required>
        <small v-if="errors.unitsSold" class="field-error">{{ errors.unitsSold }}</small>
      </label>

      <label class="resource-form__field">
        <span>DISCONTINUED DATE</span>
        <input v-model="form.discontinuedDate" class="pixel-input" type="date">
        <small v-if="errors.discontinuedDate" class="field-error">{{ errors.discontinuedDate }}</small>
      </label>

      <label class="resource-form__field resource-form__field--wide">
        <span>DESCRIPTION</span>
        <textarea v-model="form.description" class="pixel-input pixel-textarea" maxlength="1000" rows="5" />
        <small v-if="errors.description" class="field-error">{{ errors.description }}</small>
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